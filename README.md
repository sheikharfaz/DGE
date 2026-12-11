# DGE News

A news page that merges Spaceflight News and Hacker News into one list. Sign in to read, search and save favourites.

![News page on desktop](docs/screenshots/desktop-03-news.jpg)

## Run the application

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download) and Node.js 20.19+ or 22.12+.

Clone the repository:

```bash
git clone https://github.com/sheikharfaz/DGE.git
cd DGE
```

Start the API in one terminal:

```bash
cd backend
dotnet run --project src/DgeNews.Api
```

Start the web app in a second terminal:

```bash
cd frontend
npm install
npm run dev
```

Open http://localhost:5173 and sign in:

| Username | Password |
|---|---|
| `alice` | `alice123` |
| `bob` | `bob123` |

The API runs on http://localhost:5080. The web app forwards `/api` requests to it.

## Run the tests

```bash
# Backend (from the repository root)
cd backend && dotnet test DgeNews.slnx

# Frontend (from the repository root)
cd frontend && npm test && npm run lint && npm run build
```

To retake the screenshots, start both servers, then:

```bash
cd frontend
npx playwright install chromium   # first time only
npm run screenshots
```

This uses the live news sites, so a slow response can fail a run. Run it again if that happens.

## Tech stack

| Part | Built with |
|---|---|
| API | ASP.NET Core 10, JWT authentication |
| Database | SQLite with Dapper |
| Web app | React 19, TypeScript, Vite |
| State | Redux Toolkit and RTK Query |
| UI | shadcn/ui, Tailwind CSS, design tokens in DGE colours |

## Project structure

```
backend/
  src/DgeNews.Api          endpoints and authentication
  src/DgeNews.Business     login, news merging, favourites
  src/DgeNews.DataAccess   SQLite repositories and news sources
  src/DgeNews.Contracts    shared data shapes
  tests/                   unit, integration and architecture tests
frontend/
  src/features/            auth, news, favourites
  src/styles/tokens/       design tokens
docs/                      specs, decisions and screenshots
```

## API

Every endpoint except login needs `Authorization: Bearer <token>`. Tokens expire after 15 minutes.

| Method | Path | Does |
|---|---|---|
| POST | `/api/auth/login` | Returns a token |
| GET | `/api/news?search=&page=&pageSize=&source=` | Merged news, newest first |
| GET | `/api/favorites` | Your favourites |
| POST | `/api/favorites` | Saves an article |
| DELETE | `/api/favorites/{id}` | Removes one |

Full details are in the [API spec](docs/API-SPEC.md).

## Configuration

Settings are in [appsettings.json](backend/src/DgeNews.Api/appsettings.json).

| Setting | Default | Meaning |
|---|---|---|
| `News:TimeoutSeconds` | 5 | How long to wait for each news site |
| `News:CacheMinutes` | 3 | How long results are cached |
| `Jwt:ExpiryMinutes` | 15 | How long a login lasts |

The signing key in `appsettings.Development.json` is for local use only.

The favourites database is `backend/src/DgeNews.Api/news.db`. The API creates it if it is missing.

## Troubleshooting

- **"Spaceflight News is unavailable"**: that site took longer than the timeout. Search again, or raise `News:TimeoutSeconds`.
- **Port already in use**: stop whatever is using port 5080 or 5173, then start again.

## More documentation

- [Product requirements](docs/PRD.md)
- [Architecture](docs/TAD.md), including the [limits of the paging approach](docs/TAD.md#6-paging-strategy-and-its-limits)
- [Feature specs](docs/specs/README.md) and [decisions](docs/decisions/README.md)
- [Screenshots](docs/screenshots/)

---

# DGE

## Commit and push rules

- Every commit and push in this repository must be authored by **sheikharfaz** only.
- Do **not** add `Co-Authored-By: Claude` (or any other AI co-author) trailers to commit messages.
- Do not add "Generated with Claude Code" or similar attribution lines to commit messages or pull request descriptions.


# Live Coding , News Page
 
## Rules
- You may use any AI tool.
- Share your whole screen and think aloud.
- Do the Must list first. You are not expected to finish the Extra list.
- Commit to git as you go.
- In the last 20 minutes we will review your code together with AI tools closed.
 
## Task
Build a news page that shows news from two sources merged into one list.
Users must log in to see the news and can save their favourite items.
 
Sources (free, no key needed):
1. Spaceflight News
https://api.spaceflightnewsapi.net/v4/articles/?limit=10&offset=0&search=nasa
2. Hacker News
https://hn.algolia.com/api/v1/search_by_date?tags=story&query=nasa&hitsPerPage=10&page=0
 
## Must
 
### Backend — ASP.NET Core 
 
News
- GET /api/news?search=&page=&pageSize=
- Calls both sources and merges them into one list, newest first.
- Returns your own model for every item:
  id, title, summary, imageUrl, source, publishedAt, url.
  Some sources do not have every field; handle that.
- The same article can appear in both sources; show it once.
- If one source fails or is slow, still return the other one and say which source failed.
- Paging over two sources can be done simply; be ready to explain the limits of your approach.
 
Authentication
- POST /api/auth/login with username and password returns a JWT that expires in 15 minutes.
- Two demo users, kept in configuration: alice / alice123 and bob / bob123.
- /api/news works only for logged-in users.
 
Favourites
- GET /api/favorites, POST /api/favorites, DELETE /api/favorites/{id}
- Storage can be in memory or SQLite.
- A user must never see or change another user's favourites.
 
### Frontend — React + TypeScript 
- The app calls YOUR API only, never the news sources directly.
- Login page; every other page needs a logged-in user. Logout button.
- When the token expires, the user goes back to login with a clear message.
- News cards: image (or a placeholder), title, source, date, short summary.
  Clicking a card opens the article in a new tab.
- Search box and Next / Previous paging.
- Loading, error and "no results" states, and a small notice when one source is down.
- A "Save" button on each card and a "My favourites" page.
 
## Extra (only if you finish the Must list)
- Cache the news results in the API for a few minutes.
- A filter to show one source only.
- Unit tests for the merge logic.