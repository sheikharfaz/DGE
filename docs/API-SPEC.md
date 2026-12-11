# API Specification: DGE News API

Base URL (dev): `http://localhost:5080`. The SPA reaches it through the Vite proxy at `/api`.
All bodies are JSON (`application/json`). Errors use RFC 7807 **ProblemDetails**.

Auth: every endpoint except `POST /api/auth/login` needs `Authorization: Bearer <jwt>`. A missing, invalid or expired token returns **401**.

---

## POST /api/auth/login
Anonymous.

**Request**
```json
{ "username": "alice", "password": "alice123" }
```

**200 OK**
```json
{ "token": "eyJhbGciOi...", "expiresAt": "2026-12-11T12:15:00Z", "username": "alice" }
```

| Status | When |
|---|---|
| 200 | Credentials are valid |
| 400 | Username or password missing |
| 401 | Credentials are invalid (`title: "Invalid username or password"`) |

JWT claims: `sub` = username, `unique_name` = username, `jti`, `iat`, `exp` = iat + 15 min, `iss`, `aud`.

---

## GET /api/news
Authorised.

| Query | Type | Default | Rules |
|---|---|---|---|
| `search` | string | "" | Optional, trimmed, max 100 chars. Empty means the latest items. |
| `page` | int | 1 | ≥ 1 |
| `pageSize` | int | 10 | 1..50 |
| `source` *(extra)* | string | all | `spaceflight` \| `hackernews` |

`page × pageSize` must be ≤ 200, otherwise the response is 400.

**200 OK**
```json
{
  "items": [
    {
      "id": "sfn-41163",
      "title": "APOD: 2026 December 11 – Galaxies in the Furnace",
      "summary": "Each day a different image ...",
      "imageUrl": "https://assets.science.nasa.gov/...jpg",
      "source": "Spaceflight News",
      "publishedAt": "2026-12-11T05:05:00Z",
      "url": "https://science.nasa.gov/image-article/apod-2026-december-11-galaxies-in-the-furnace/"
    },
    {
      "id": "hn-50848219",
      "title": "Chandra confirms two supermassive black holes 570 light-years apart",
      "summary": null,
      "imageUrl": null,
      "source": "Hacker News",
      "publishedAt": "2026-12-11T03:32:50Z",
      "url": "https://science.nasa.gov/missions/chandra/..."
    }
  ],
  "page": 1,
  "pageSize": 10,
  "hasMore": true,
  "failedSources": []
}
```

The same request with Hacker News down returns **200** with `"failedSources": ["Hacker News"]` and only Spaceflight items.

| Status | When |
|---|---|
| 200 | At least one source succeeded (check `failedSources`) |
| 400 | Invalid paging or source values |
| 401 | Not authenticated |
| 503 | Every requested source failed. `extensions.failedSources` lists them. |

---

## GET /api/favorites
Authorised. Returns **only the caller's** favourites, newest saved first.

**200 OK**
```json
[
  {
    "id": "sfn-41163",
    "title": "...", "summary": "...", "imageUrl": "...",
    "source": "Spaceflight News", "publishedAt": "2026-12-11T05:05:00Z", "url": "https://...",
    "savedAt": "2026-12-11T11:02:13Z"
  }
]
```

## POST /api/favorites
Authorised. The body is the `NewsItem` snapshot, so the SPA sends the card it already has.
```json
{ "id": "sfn-41163", "title": "...", "summary": "...", "imageUrl": "...",
  "source": "Spaceflight News", "publishedAt": "2026-12-11T05:05:00Z", "url": "https://..." }
```
| Status | When |
|---|---|
| 201 | Created. `Location: /api/favorites/{id}`, body = the favourite |
| 200 | Already saved by this user (idempotent), body = the existing favourite |
| 400 | `id`, `title` or `url` missing, or the URL is not absolute http(s) |
| 401 | Not authenticated |

## DELETE /api/favorites/{id}
Authorised. `{id}` is the article ID (for example `hn-50848219`).

| Status | When |
|---|---|
| 204 | Removed |
| 404 | The caller has no favourite with that ID. This is also returned when **another** user has one, so the API never reveals other users' data. |
| 401 | Not authenticated |

---

## Examples (curl)
```bash
TOKEN=$(curl -s -X POST localhost:5080/api/auth/login -H 'Content-Type: application/json' \
  -d '{"username":"alice","password":"alice123"}' | jq -r .token)

curl -s "localhost:5080/api/news?search=nasa&page=1&pageSize=10" -H "Authorization: Bearer $TOKEN" | jq
curl -s -X POST localhost:5080/api/favorites -H "Authorization: Bearer $TOKEN" -H 'Content-Type: application/json' \
  -d '{"id":"hn-1","title":"T","url":"https://example.com","source":"Hacker News","publishedAt":"2026-12-11T00:00:00Z"}'
curl -s localhost:5080/api/favorites -H "Authorization: Bearer $TOKEN" | jq
curl -i -X DELETE localhost:5080/api/favorites/hn-1 -H "Authorization: Bearer $TOKEN"
```
