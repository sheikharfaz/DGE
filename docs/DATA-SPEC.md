# Data Specification

Related: [API spec](API-SPEC.md) · [TAD](TAD.md)

## 1. `NewsItem` (our public model)
| Field | Type | Nullable | Notes |
|---|---|---|---|
| `id` | string | no | Namespaced and stable: `sfn-{id}` or `hn-{objectID}` |
| `title` | string | no | Trimmed. Items with no title are dropped. |
| `summary` | string | **yes** | Plain text. HTML is stripped and whitespace collapsed. The UI clamps it to 3 lines. |
| `imageUrl` | string | **yes** | Absolute URL, or null. The UI shows a placeholder for null. |
| `source` | string | no | `"Spaceflight News"` or `"Hacker News"` |
| `publishedAt` | DateTimeOffset (UTC, ISO-8601) | no | Used for newest-first sorting |
| `url` | string | no | Absolute link to the original article |

## 2. Source mapping

### Spaceflight News, `GET v4/articles/?limit={n}&offset=0&search={q}&ordering=-published_at`
| Source field | → NewsItem |
|---|---|
| `id` (int) | `id = "sfn-" + id` |
| `title` | `title` |
| `summary` | `summary` (empty → null) |
| `image_url` | `imageUrl` (empty → null) |
| `published_at` | `publishedAt` |
| `url` | `url` |
| *(constant)* | `source = "Spaceflight News"` |
| `next != null` | source `hasMore` |

Note: the path must keep the trailing slash (`/articles/`), because without it the API redirects.
`limit` is capped at 100 per call, so a fetch larger than 100 takes two calls.

### Hacker News (Algolia), `GET api/v1/search_by_date?tags=story&query={q}&hitsPerPage={n}&page=0`
| Source field | → NewsItem |
|---|---|
| `objectID` | `id = "hn-" + objectID` |
| `title` | `title` (null or empty → the item is dropped) |
| `story_text` | `summary` = HTML stripped and entities decoded, or null |
| *(none)* | `imageUrl = null` |
| `created_at` | `publishedAt` |
| `url` | `url`. **If null** (Ask HN or Show HN posts), use `https://news.ycombinator.com/item?id={objectID}` |
| *(constant)* | `source = "Hacker News"` |
| `page + 1 < nbPages` | source `hasMore` |

## 3. Dedupe rules (`NewsMerger`)
1. **URL key.** Parse as a URI, lower-case the host, strip a leading `www.`, ignore the scheme and fragment, trim the trailing `/`, and remove tracking parameters (`utm_*`, `fbclid`, `gclid`, `ref`). Other query parameters are kept and sorted ([ADR-0017](decisions/README.md)). Result: `host/path?query`.
2. **Title key.** Lower case, keep only letters and digits, collapse to one string.
3. Two items are duplicates if **either** key matches. Normalised titles shorter than 16 characters are not used for matching, to avoid false merges on generic titles.
4. **Winner:** the item with more populated optional fields (`imageUrl`, `summary`). On a tie, the first source in configured order (Spaceflight) wins. The winner keeps the **earliest** `publishedAt` of the group.
5. **Order:** `publishedAt` descending, then `id` ascending as a tiebreak.

## 4. SQLite schema (favourites)
```sql
CREATE TABLE IF NOT EXISTS Favorites (
    Id          INTEGER PRIMARY KEY AUTOINCREMENT,
    Username    TEXT    NOT NULL,
    ArticleId   TEXT    NOT NULL,
    Title       TEXT    NOT NULL,
    Summary     TEXT    NULL,
    ImageUrl    TEXT    NULL,
    Source      TEXT    NOT NULL,
    PublishedAt TEXT    NOT NULL,   -- ISO-8601 UTC
    Url         TEXT    NOT NULL,
    SavedAt     TEXT    NOT NULL,   -- ISO-8601 UTC
    UNIQUE (Username, ArticleId)
);
CREATE INDEX IF NOT EXISTS IX_Favorites_Username ON Favorites (Username);
```

Repository queries (all parameterised, all scoped to the user):
```sql
-- list
SELECT ... FROM Favorites WHERE Username = @Username ORDER BY SavedAt DESC;
-- add (idempotent)
INSERT OR IGNORE INTO Favorites (...) VALUES (...);   -- rows affected: 1 = created, 0 = existed
-- remove
DELETE FROM Favorites WHERE Username = @Username AND ArticleId = @ArticleId;  -- 0 rows → 404
```

## 5. Configured users
Kept in `appsettings.json` under `Auth:Users` (demo only, plaintext):
| Username | Password |
|---|---|
| alice | alice123 |
| bob | bob123 |
