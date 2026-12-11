# PRD: DGE News Page

| | |
|---|---|
| Status | Approved for build |
| Owner | sheikharfaz |
| Last updated | 2026-12-11 |
| Related | [TAD](TAD.md) · [API spec](API-SPEC.md) · [Data spec](DATA-SPEC.md) · [Phases](PHASES.md) |

## 1. Problem
Space and tech news is spread across many sites. People following NASA and spaceflight news want **one list, newest first, without duplicates**, and a way to **keep the articles they care about**.

## 2. Goals
- G1: Show news from **Spaceflight News** and **Hacker News** merged into one list, newest first.
- G2: Only signed-in users can see the news.
- G3: Each user can save their own favourites and manage them, and **no user can see or change another user's favourites**.
- G4: The page keeps working when one news source is down, and tells the user which source failed.

## 3. Non-goals
- User sign-up, password reset, roles. The two demo users come from configuration.
- Showing the full article in the app. The app links out to the original.
- Real-time updates, notifications, or mobile apps.
- Production deployment and scaling. The build targets a local demo.

## 4. Users
| User | Description |
|---|---|
| **alice** (`alice` / `alice123`) | Demo reader. Searches NASA news and saves a few articles. |
| **bob** (`bob` / `bob123`) | Second demo reader, used to show that favourites are kept separate. |

## 5. User stories and acceptance criteria

### Must

**US-1 Sign in**: As a user I can sign in with my username and password.
- AC1: Correct credentials take me to the News page.
- AC2: Wrong credentials show "Invalid username or password" and I stay on the login page.
- AC3: The API issues a JWT that expires **15 minutes** after sign-in.

**US-2 Protected pages**: As the product owner I want every page except Login to need a signed-in user.
- AC1: Opening `/` or `/favorites` while signed out sends me to `/login`.
- AC2: `GET /api/news` and every `/api/favorites` endpoint return **401** without a valid token.

**US-3 Sign out**: As a user I can sign out.
- AC1: A Logout button is visible on every signed-in page. Clicking it removes the token and goes to `/login`.

**US-4 Session expiry**: As a user whose session has expired I am told clearly what happened.
- AC1: When the token expires, or any API call returns 401, I go to `/login` and see *"Your session has expired. Please sign in again."*

**US-5 Merged news list**: As a user I see one list of news from both sources, newest first.
- AC1: Every item has id, title, summary, image, source, published date and URL.
- AC2: Missing fields are handled. A missing image shows a placeholder, a missing summary shows nothing, and a Hacker News item with no URL links to its HN discussion page.
- AC3: The same article from both sources appears **only once**.
- AC4: The app calls **only our API**, never the news sources directly.

**US-6 News card**: As a user I see each item as a card with the image or a placeholder, title, source, date and a short summary.
- AC1: Clicking the card opens the article in a **new tab**.
- AC2: The summary is shortened to about 3 lines.

**US-7 Search and paging**: As a user I can search and move between pages.
- AC1: Submitting the search box reloads the list for that term, starting at page 1.
- AC2: Next and Previous buttons move between pages. Previous is disabled on page 1, and Next is disabled when there are no more results.

**US-8 UI states**: As a user I always know what is happening.
- AC1: A loading indicator shows while data loads.
- AC2: An error message with a Retry button shows when the request fails.
- AC3: "No results" shows when the search matches nothing.
- AC4: A small notice shows when one source is down, for example *"Hacker News is unavailable right now, showing results from other sources."*

**US-9 Partial failure**: As a user I still get news when one source fails or is slow.
- AC1: The API returns the items from the working source plus a `failedSources` list.
- AC2: A slow source is cut off after a timeout (5 s by default) and counts as failed.

**US-10 Favourites**: As a user I can save articles and see them on a "My favourites" page.
- AC1: Every card has a Save button. Saved items show "Saved", and clicking it again removes the favourite.
- AC2: The "My favourites" page lists my saved items with a Remove action.
- AC3: alice never sees bob's favourites, and the reverse. Deleting another user's favourite by ID fails with 404.
- AC4: Favourites survive an API restart (SQLite).

### Extra (only after all Must items are done)
- **US-11 Caching**: Repeating a search within 3 minutes is served from the API cache. Failed source responses are not cached.
- **US-12 Source filter**: The user can choose All, Spaceflight News or Hacker News.
- **US-13 Merge tests**: Unit tests cover merge, dedupe, ordering and paging.

## 6. UX states summary
| Screen | States |
|---|---|
| Login | idle, submitting, invalid credentials, session-expired banner |
| News | loading, loaded, empty ("No results"), error (with Retry), partial (source-down notice) |
| Favourites | loading, loaded, empty ("You have no favourites yet"), error |

## 7. Success metrics (demo)
- Every Must acceptance criterion above can be shown live.
- The news API answers in under 6 s, even when a source hangs, because of the timeout.
- Automated tests for merge, dedupe and favourites isolation pass.

## 8. Risks and assumptions
- The upstream APIs are free, need no key, and may rate-limit or slow down. The per-source timeout and caching reduce the impact.
- Merged paging across two sources cannot be exact. The limits are documented in [TAD §6](TAD.md#6-paging-strategy-and-its-limits).
- The demo users keep plaintext passwords in configuration. This is acceptable for the demo only.
