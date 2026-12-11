# Delivery Plan: Phases and Tasks

Rules from the brief: do the **Must** items first and the **Extra** items after. **Commit at the end of every phase** (author: sheikharfaz, no AI co-author or attribution lines).

Legend: ☐ to do · ☑ done

---

## Phase 0: Docs and scaffolding
| # | Task | Output |
|---|---|---|
| 0.1 | PRD, TAD, API spec, data spec, this plan | `docs/*.md` |
| 0.2 | Backend solution: `DgeNews.slnx`, `DgeNews.Api` (net10.0 web), `DgeNews.Api.Tests` (xUnit) | `backend/` |
| 0.3 | Frontend: Vite `react-ts` template plus `react-router-dom` | `frontend/` |
| 0.4 | `.gitignore` (bin/obj, node_modules, dist, `*.db`) | root |

**DoD:** `dotnet build` and `npm run build` succeed. ☑

## Phase 1: Backend authentication *(Must)*
| # | Task |
|---|---|
| 1.1 | `JwtOptions` and `DemoUserOptions` bound from config, with alice and bob in `appsettings.json` |
| 1.2 | `JwtTokenService.Create(username)`: HS256, `sub`, `jti`, 15-minute `exp` |
| 1.3 | `AddAuthentication().AddJwtBearer(...)` with `ClockSkew = 0` and a fallback policy requiring an authenticated user |
| 1.4 | `POST /api/auth/login` (AllowAnonymous), 400/401 ProblemDetails |
| 1.5 | ProblemDetails and the exception handler |

**DoD:** login works for both users, a wrong password returns 401, and protected endpoints return 401 without a token. ☐

## Phase 2: News aggregation *(Must, the core)*
| # | Task |
|---|---|
| 2.1 | `NewsItem` record, `INewsSource`, `SourceFetchResult` |
| 2.2 | `SpaceflightNewsSource`: DTOs, mapping, empty → null, limit chunking above 100 |
| 2.3 | `HackerNewsSource`: DTOs, mapping, URL fallback, HTML strip |
| 2.4 | `NewsMerger`: URL and title normalisation, dedupe, richer-wins, sort, page slice, `hasMore` |
| 2.5 | `NewsAggregator`: `Task.WhenAll`, per-source timeout through a linked CTS, catch → `failedSources`, 503 when all fail |
| 2.6 | `GET /api/news` with query validation and caps |
| 2.7 | Unit tests: merger plus aggregator with fake failing and slow sources |

**DoD:** tests pass, curl shows merged and de-duplicated results, and a broken source URL gives a partial result with `failedSources`. ☐

## Phase 3: Favourites *(Must)*
| # | Task |
|---|---|
| 3.1 | `DbInitializer`: create the table and index at startup |
| 3.2 | `FavoriteRepository` (Dapper): `GetAllAsync(user)`, `AddAsync(user, item)`, `RemoveAsync(user, id)` |
| 3.3 | `GET`/`POST`/`DELETE /api/favorites`, with the user taken from the `sub` claim |
| 3.4 | Integration tests: isolation (alice and bob), idempotent POST, 404 on a foreign delete, 401 without a token |

**DoD:** tests pass and data survives a restart. ☐

## Phase 4: Frontend foundation and auth *(Must)*
| # | Task |
|---|---|
| 4.1 | Vite proxy `/api → http://localhost:5080` and types matching the API spec |
| 4.2 | `api/client.ts`: fetch wrapper with Bearer header, JSON, ProblemDetails → `ApiError`, 401 → unauthorised handler |
| 4.3 | `AuthContext`: login, logout, token in sessionStorage, timer to `exp` → expire |
| 4.4 | `ProtectedRoute`, `LoginPage` (errors plus the expired-session message), `Layout` (nav plus Logout) |

**DoD:** login and logout work, and expiry (`Jwt:ExpiryMinutes=1`) sends the user back to login with the message. ☐

## Phase 5: Frontend news and favourites *(Must)*
| # | Task |
|---|---|
| 5.1 | `NewsPage`: search box (submit), Previous and Next, state kept in the URL query string |
| 5.2 | `NewsCard`: image or placeholder, title, source, date, clamped summary, link opens in a new tab, Save button |
| 5.3 | `StatusView` (loading, error with Retry, empty) and `SourceNotice` (source down) |
| 5.4 | `FavoritesContext` (set of saved IDs) and `FavoritesPage` with Remove |
| 5.5 | Basic responsive styling |

**DoD:** every frontend Must item can be shown in the browser. ☐

## Phase 6: Extras
| # | Task |
|---|---|
| 6.1 | `IMemoryCache` per source and query for 3 minutes. Failures are not cached. |
| 6.2 | `source` filter: API parameter plus a UI dropdown |
| 6.3 | More merge test edge cases |

**DoD:** a repeated query does not reach upstream, and the filter works from start to finish. ☐

## Phase 7: Hardening and handover
| # | Task |
|---|---|
| 7.1 | Run instructions in the README (the brief and commit rules stay untouched) |
| 7.2 | Full verification pass (see the TAD testing strategy and the plan's verification list) |
| 7.3 | Review the talking points in TAD §11 |

**DoD:** a clean clone runs with `dotnet run` and `npm run dev`, and all tests are green. ☐
