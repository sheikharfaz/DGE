# Frontend agent guide (React + TypeScript)

## Commands (from `frontend/`)
- `npm run dev` → http://localhost:5173 (proxies `/api` to :5080)
- `npm run build` · `npm test` · `npm run lint` (oxlint + token + contrast checks)
- `npm run screenshots` (Playwright; API and dev server must be running)

## Layout
| Folder | Contents |
|---|---|
| `src/app/` | store, typed hooks, router, listener middleware |
| `src/services/` | `baseApi` and API types (mirror docs/API-SPEC.md) |
| `src/features/<name>/` | slices, RTK Query endpoints, pages, feature components |
| `src/components/ui/` | shadcn primitives |
| `src/components/` | shared composed components |
| `src/styles/tokens/` | design tokens |

Import with `@/`.

## State
- Server data lives in RTK Query only. Never copy it into a slice.
- The only slice is `auth`. Use `useAppSelector` / `useAppDispatch`.
- Logout resets the API cache so one user never sees another's data.

## Design tokens
- `primitives.css` (raw values) → `semantic.css` (meaning) → `components.css` (component knobs).
- Use semantic utilities: `bg-surface`, `text-fg-muted`, `border-border`, `text-interactive`.
- No hex, `rgb()`, default Tailwind palette (`bg-blue-500`) or arbitrary values (`p-[13px]`) in components. `npm run lint` fails on them.

## No AI slop
No gradients, glassmorphism, glows, emoji, sparkle icons, oversized heroes, centred-everything, pill-shaped everything, entrance animations or marketing filler. Government-grade editorial: strong type hierarchy, 1px rules, one accent, real empty/loading/error states.

## Accessibility
Visible focus ring, labelled inputs, keyboard reachable actions, `rel="noopener noreferrer"` on external links, respect reduced motion.
