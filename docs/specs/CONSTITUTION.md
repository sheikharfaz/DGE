# Constitution: non-negotiable rules

## Guard rails for any agent or developer
1. Work starts from a **task ID**. No task → stop and ask.
2. Touch only the files listed on the task's `Files:` line. Need another file? Update the task first.
3. Ambiguous spec or unknown library API → ask, or check the official docs. **Never guess.**
4. After each task update its status, `docs/IMPLEMENTATION-LOG.md` and `TRACEABILITY.md`.
5. An architecture change needs a new ADR in `docs/decisions/` **before** the code changes.
6. No unrequested features, refactors or dependency changes.

## Stack
- Backend: .NET 10 Minimal APIs, **3 layers** `Api → Business → DataAccess` + `Contracts` (ADR-0012). Dapper + SQLite. No EF Core, MediatR or AutoMapper.
- Frontend: React 19 + TypeScript + Vite, Redux Toolkit + RTK Query (ADR-0013), shadcn/ui, Tailwind v4.

## Design
- Every colour, radius and font goes through **design tokens** (ADR-0014). Hex values live only in `frontend/src/styles/tokens/primitives.css`. `npm run lint` enforces this.
- DGE Abu Dhabi palette (ADR-0015). English only.
- **No AI slop:** no gradients, glassmorphism, glows, emoji, sparkle icons, oversized heroes, centred-everything layouts, pill-shaped everything, staggered fade-ins or marketing filler copy.

## Security
- The username comes from the JWT `sub` claim only. Every favourites query filters by it.
- Parameterised SQL only. No `dangerouslySetInnerHTML`.

## Commits
- Authored by **sheikharfaz** only. No `Co-Authored-By` or "Generated with" lines.
