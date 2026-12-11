# DGE News: agent guide

News page merging Spaceflight News and Hacker News, with login and per-user favourites.

## Map
| Path | What |
|---|---|
| `backend/` | .NET 10 API, 3 layers. Read [backend/AGENTS.md](backend/AGENTS.md). |
| `frontend/` | React + TypeScript SPA. Read [frontend/AGENTS.md](frontend/AGENTS.md). |
| `docs/` | PRD, TAD, API and data specs, feature specs, decisions, implementation log. |

## Before you change anything
1. Read [docs/specs/CONSTITUTION.md](docs/specs/CONSTITUTION.md).
2. Find the task in `docs/specs/F*/tasks.md`. No task → add one to the spec and ask for approval.
3. Touch only that task's files.
4. Unsure about behaviour or an API? Ask or read the docs. Do not guess.
5. Afterwards update the task status, `docs/IMPLEMENTATION-LOG.md` and `docs/specs/TRACEABILITY.md`.
6. Architecture change → new ADR first.

## Commits
Authored by **sheikharfaz** only. No `Co-Authored-By` trailers, no "Generated with" lines.
