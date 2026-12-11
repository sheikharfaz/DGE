# Implementation log

Append-only. Newest at the bottom.

## 2026-12-11 · S1/S3 Spec system
- Files: `docs/specs/`, `docs/decisions/`, TAD, DATA-SPEC, PHASES.
- Notes: the owner approved the whole plan with a single "go ahead and complete the project", so specs were not reviewed one by one.
- Deviation: DATA-SPEC URL dedupe rule corrected (ADR-0017).

## 2026-12-11 · S4–S7 Backend (F01-T01..T04, F02-T01..T06, F03-T01..T04)
- Files: `backend/src/{Contracts,DataAccess,Business,Api}`, `backend/tests/*`.
- Verification: `dotnet test` → 52 passed (25 unit, 23 integration, 4 architecture). Live smoke test: merged results, 401/400 ProblemDetails, partial failure with Hacker News unreachable.
- Notes: Microsoft packages pinned to 10.0.* (11.x does not match net10.0). `Microsoft.Bcl.Cryptography` referenced directly to clear advisory GHSA-jhxf-6qff-p2jg.

## 2026-12-11 · S8–S10 Web app (F01-T05..T06, F02-T07, F03-T05, F04-T01..T03, F05-T01..T02)
- Files: `frontend/src/**`, `frontend/scripts/`, `frontend/vite.config.ts`.
- Verification: `npm test` 6 passed · `npm run lint` clean, 16/16 contrast pairs pass AA · `npm run build` ok.
- Notes: the shadcn CLI generated `import { cn } from "cn"` and installed an npm package of that name; imports now use `@/lib/utils` and the package was removed. Light edits to shadcn files: removed shadows, token colours for borders and destructive text.
- Product choice: the news page defaults to the search "nasa", because an empty query returns an unfiltered Hacker News firehose that crowds out Spaceflight News. Submitting an empty search still shows it.

## 2026-12-11 · S11 Verification (F05-T03)
- Playwright walkthrough at 375 / 768 / 1280: all checks pass; screenshots in `docs/screenshots/`.
- Found and fixed: 64px horizontal overflow at 768; near-black default borders; solid-blue image placeholders overpowering the list; disabled-looking sign-in button.
- Real expiry confirmed with `Jwt__ExpiryMinutes=1`: idle browser returned to `/login` after 59s.
- Known: the live Spaceflight API sometimes exceeds the 5s timeout. The app shows the partial result as designed; the walkthrough (live data) can then fail and needs a rerun.

## 2026-12-11 · Commit demo database (owner request)
- Files: `.gitignore`, `backend/src/DgeNews.Api/news.db`.
- Contents: schema plus two demo favourites for `alice`. The API still creates the file if it is missing.
