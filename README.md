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

---

## Run it
Needs .NET 10 SDK and Node 20.19+ (or 22.12+).

```bash
# Terminal 1: API on http://localhost:5080
cd backend && dotnet run --project src/DgeNews.Api

# Terminal 2: web app on http://localhost:5173
cd frontend && npm install && npm run dev
```
Sign in with `alice` / `alice123` or `bob` / `bob123`.

## Check it
```bash
cd backend  && dotnet test DgeNews.slnx
cd frontend && npm test && npm run lint && npm run build
# With both servers running (first time: npx playwright install chromium)
cd frontend && npm run screenshots
```
The screenshot walkthrough uses the live news APIs, so a slow source can make a run fail; run it again.

## Where things are
- [Specs and traceability](docs/specs/README.md) · [Decisions](docs/decisions/README.md) · [Implementation log](docs/IMPLEMENTATION-LOG.md)
- [Architecture](docs/TAD.md) (paging limits in §6) · [API](docs/API-SPEC.md)
- [Screenshots](docs/screenshots/)
