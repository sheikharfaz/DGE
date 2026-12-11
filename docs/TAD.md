# TAD: Technical Architecture Document, DGE News Page

Related: [PRD](PRD.md) · [API spec](API-SPEC.md) · [Data spec](DATA-SPEC.md) · [Phases](PHASES.md)

## 1. Overview
A React + TypeScript single-page app (SPA) talks **only** to an ASP.NET Core 10 Minimal API. The API authenticates users with JWT, fetches news from two public sources in parallel, merges and de-duplicates the results, and stores per-user favourites in SQLite through Dapper.

```
┌──────────────────────┐   /api/* (Vite proxy in dev)   ┌───────────────────────────────────────┐
│  React + TS (Vite)   │ ─────────────────────────────▶ │  ASP.NET Core 10 Minimal API          │
│  Login / News / Favs │ ◀───────────────────────────── │                                       │
└──────────────────────┘        JSON + Bearer JWT       │  Auth ── JwtTokenService              │
                                                        │  News ── NewsAggregator ─┬─ Spaceflight├─▶ api.spaceflightnewsapi.net
                                                        │          NewsMerger      └─ HackerNews ├─▶ hn.algolia.com
                                                        │          (IMemoryCache)               │
                                                        │  Favorites ── Repository (Dapper) ────┼─▶ SQLite file (news.db)
                                                        └───────────────────────────────────────┘
```

## 2. Technology choices
| Concern | Choice | Why |
|---|---|---|
| Backend | ASP.NET Core **10**, Minimal APIs | Required by the brief. Minimal APIs keep the code small and easy to read. |
| Auth | `Microsoft.AspNetCore.Authentication.JwtBearer`, HS256 | Standard and stateless. Covers the 15-minute expiry requirement. |
| HTTP clients | `IHttpClientFactory` typed clients | Pooled handlers, base addresses set in config, easy to fake in tests. |
| Storage | SQLite + **Dapper** (`Microsoft.Data.Sqlite`) | Survives restarts with no extra server. Dapper keeps the SQL visible and needs no migrations. |
| Cache (extra) | `IMemoryCache` | Enough for a single instance. |
| Tests | xUnit + `Microsoft.AspNetCore.Mvc.Testing` | Unit tests for the merger, integration tests for auth and ownership. |
| Frontend | Vite + React + TypeScript + react-router | Required by the brief. Vite gives a fast dev loop and a built-in proxy. |
| Frontend state | React Context (auth, favourites) + local state | The app is small, so Redux or React Query would be more than it needs. |

## 3. Backend components
```
backend/src/DgeNews.Api
├── Program.cs                 composition root: options, auth, http clients, endpoints
├── Auth/
│   ├── JwtOptions             Issuer, Audience, SigningKey, ExpiryMinutes (15)
│   ├── DemoUserOptions        list of { Username, Password } from config
│   ├── JwtTokenService        Create(username) → (token, expiresAt)
│   └── AuthEndpoints          POST /api/auth/login (anonymous)
├── News/
│   ├── NewsItem               our public model (record)
│   ├── INewsSource            Name + FetchAsync(search, count, ct) → SourceFetchResult
│   ├── SpaceflightNewsSource  typed HttpClient + DTO + mapping
│   ├── HackerNewsSource       typed HttpClient + DTO + mapping (URL fallback, HTML strip)
│   ├── NewsMerger             PURE: normalise → dedupe → sort → page   (unit-tested)
│   ├── NewsAggregator         parallel fetch, per-source timeout, failure capture, cache
│   └── NewsEndpoints          GET /api/news (authorised)
└── Favorites/
    ├── DbInitializer          CREATE TABLE IF NOT EXISTS at startup
    ├── FavoriteRepository     Dapper; every query filtered by Username
    └── FavoritesEndpoints     GET/POST/DELETE /api/favorites (authorised)
```

**Dependency rule:** endpoints → services → sources/repository. `NewsMerger` has no dependencies, so it is pure and can be tested on its own.

## 4. Key request flows

### 4.1 Login
1. SPA `POST /api/auth/login {username, password}`.
2. The API looks up the user in `DemoUserOptions` and compares passwords in constant time.
3. On a match it returns `{ token, expiresAt, username }`. The JWT has `sub=username`, `exp=now+15m`, and the configured issuer and audience. Otherwise it returns 401 ProblemDetails.
4. The SPA stores the token in `sessionStorage` and schedules a logout at `expiresAt`.

### 4.2 News with partial failure
1. SPA `GET /api/news?search=nasa&page=2&pageSize=10` with a Bearer token.
2. JWT middleware validates the token (lifetime with `ClockSkew = 0`). If it fails the response is 401.
3. `NewsAggregator` computes `fetchCount = page × pageSize` (capped) and starts **both** sources with `Task.WhenAll`. Each one runs under a linked `CancellationTokenSource` with `CancelAfter(timeout)`.
4. Each source returns a `SourceFetchResult` (Ok, items, hasMore) or is caught: `TaskCanceledException`, `HttpRequestException` or `JsonException` → Failed(name, reason) and a log entry.
5. `NewsMerger.Merge(allItems)` → dedupe → sort by `PublishedAt` descending → `Page(page, pageSize)`.
6. The response is `{ items, page, pageSize, hasMore, failedSources }`. If **every** source failed the response is **503** ProblemDetails listing the failed sources.

### 4.3 Save favourite
1. SPA `POST /api/favorites` with the `NewsItem` snapshot.
2. The endpoint reads the **username from the JWT `sub` claim**, never from the body.
3. `INSERT OR IGNORE` on `UNIQUE(Username, ArticleId)` → 201 Created (new) or 200 OK (already saved).

## 5. Architecture decisions (ADRs)
| # | Decision | Alternatives | Rationale |
|---|---|---|---|
| ADR-1 | Minimal APIs with `MapGroup` per feature | Controllers | Less code and the same features for an API this small. |
| ADR-2 | `ClockSkew = TimeSpan.Zero` | Default 5 min | The default would let a "15-minute" token live for 20 minutes. |
| ADR-3 | Authorization **fallback policy** = authenticated user | `[Authorize]` per endpoint | Endpoints are secure by default. Only `/api/auth/login` is `AllowAnonymous`. |
| ADR-4 | `INewsSource` abstraction, one class per source | One big service | Adding a third source means one new class. It also makes faking a failure easy in tests. |
| ADR-5 | Per-source timeout and catch, returned as data (`failedSources`) | Polly, or letting exceptions bubble | Meets "one source fails or is slow" with no extra dependency. Polly could be added later. |
| ADR-6 | Dedupe on normalised URL, then normalised title | Fuzzy matching | Predictable and explainable. Fuzzy matching risks false merges. |
| ADR-7 | Over-fetch paging (§6) | Keyset cursor | Simplest correct ordering for a merged list. The limits are documented. |
| ADR-8 | Favourites store an **article snapshot** | Store the ID only | The sources cannot reliably look an article up by ID, and the list must render offline from the sources. |
| ADR-9 | SQLite + Dapper, schema created on startup | EF Core + migrations | Plain SQL is easy to read in review, and one table needs no migrations. |
| ADR-10 | Vite dev proxy for `/api` | CORS | The browser sees one origin. The SPA can only reach our API. |
| ADR-11 | Token in `sessionStorage` | Memory only, or an httpOnly cookie | It survives a page refresh and is cleared when the tab closes. The XSS trade-off is noted in §8. |

## 6. Paging strategy and its limits
**Approach:** to serve page *p* with size *n*, fetch the **top p·n** items from each source (offset 0), then merge, dedupe and sort, and return items `(p−1)·n` to `p·n`. `hasMore` = merged count > p·n **or** any healthy source reports more results.

**Why:** each source is sorted on its own. Taking "page p from each source" and interleaving would give the wrong global order. Over-fetching from the start keeps the merged order correct.

**Limits (be ready to explain these):**
1. **Cost grows with the page number.** Page 10 of size 10 fetches 100 items from each source. Mitigations: caps (`pageSize ≤ 50`, `p·n ≤ 200`) plus the cache.
2. **Pages can shift.** New articles published between requests push items down, so the user may see an item twice or miss one across pages.
3. **Dedupe changes counts.** Removing duplicates means a page can draw on items the sources counted as belonging to a later page. Page sizes stay correct because slicing happens after dedupe.
4. **No exact total count.** Each source has its own total, and duplicates overlap. Only `hasMore` is reported.
5. **Deep paging is capped.** Requests beyond the cap return 400.
6. **Search semantics differ.** Each source matches the search term in its own way (full text versus title), so results are not uniformly relevant.

**Better alternative (not built):** keyset or cursor paging. The client sends `before=<publishedAt of last item>`, and each source is asked for items older than that time (Spaceflight `published_at_lt`, HN `numericFilters=created_at_i<…`). The cost stays constant per page and pages stay stable.

## 7. Error handling
- Unhandled exceptions become RFC 7807 **ProblemDetails** through `AddProblemDetails()` and `UseExceptionHandler()`. Stack traces are never returned.
- Validation errors (bad page or pageSize, missing body fields) return 400 ValidationProblem.
- Upstream failures are **data, not errors**. They are reported in `failedSources` and logged at Warning level with the source name and reason.

## 8. Security model
| Threat | Control |
|---|---|
| Reading or changing another user's favourites | The username always comes from the token's `sub`. Every SQL statement has `WHERE Username=@Username`. Delete returns 404 (not 403) so it never confirms that an item exists. |
| Token replay after expiry | `exp` = 15 min, `ClockSkew = 0`, and the SPA logs out at `exp` and on any 401. |
| Credential timing attacks | `CryptographicOperations.FixedTimeEquals` for password comparison. |
| SQL injection | Only parameterised Dapper queries. |
| XSS through article content | React escapes text by default. HN `story_text` HTML is stripped on the server. No `dangerouslySetInnerHTML`. |
| Token theft through XSS | sessionStorage can be read by injected scripts. This is accepted for the demo. In production use an httpOnly, SameSite cookie with CSRF protection. |
| Tab-nabbing | External links use `rel="noopener noreferrer"`. |
| Secrets | The signing key is in `appsettings.Development.json` for the demo only. In production use user-secrets, environment variables or Key Vault. |

## 9. Configuration
```jsonc
{
  "Jwt":  { "Issuer": "DgeNews", "Audience": "DgeNews.Client", "SigningKey": "<32+ chars>", "ExpiryMinutes": 15 },
  "Auth": { "Users": [ { "Username": "alice", "Password": "alice123" }, { "Username": "bob", "Password": "bob123" } ] },
  "News": {
    "TimeoutSeconds": 5, "CacheMinutes": 3, "MaxPageSize": 50, "MaxFetch": 200,
    "Spaceflight": { "BaseUrl": "https://api.spaceflightnewsapi.net/" },
    "HackerNews":  { "BaseUrl": "https://hn.algolia.com/" }
  },
  "ConnectionStrings": { "Favorites": "Data Source=news.db" }
}
```

## 10. Testing strategy
| Level | What |
|---|---|
| Unit | `NewsMerger`: dedupe by URL variants and by title, richer item wins, newest first, deterministic tiebreak, page slicing, `hasMore`. Source mapping: null URL, HTML strip, missing image. |
| Unit | `NewsAggregator` with fake sources: one throws, one hangs past the timeout, both fail (503). |
| Integration | `WebApplicationFactory`: 401 without a token, login works, alice and bob favourites isolation, idempotent POST. |
| Manual | Browser walkthrough of every PRD acceptance criterion. |

## 11. Review talking points
- **Paging limits** (see §6) and the cursor-based alternative.
- **Dedupe heuristic.** False negatives happen when the same story has different URLs, such as AMP pages or syndication. False positives happen when two different articles share a generic title. Matching on URL first reduces the second.
- **`ClockSkew = 0`** and why the default skew matters.
- **Ownership enforcement** lives in the data layer: user identity from the token only, and 404 for other users' items.
- **Timeouts.** `HttpClient.Timeout` versus a per-call linked cancellation token. The linked token also cancels when the client disconnects.
- **For production I would change:** hashed passwords or an external identity provider, refresh tokens, a distributed cache (Redis), keyset paging, Polly retries and circuit breaker, structured logging and metrics, and a hosted database.
