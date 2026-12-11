# Spec-driven development

Nothing is built without a spec. Every change traces back to a requirement.

## Flow
1. **PRD** user story (`US-n`) → 2. **Feature spec** (`spec.md`: requirements and acceptance criteria) → 3. **Tasks** (`tasks.md`) → 4. Code + tests → 5. **Log** + **traceability**.

## IDs
| Kind | Format | Example |
|---|---|---|
| User story | `US-n` (in the PRD) | `US-10` |
| Requirement | `Fnn-REQ-nn` | `F03-REQ-03` |
| Acceptance criterion | `Fnn-AC-nn.n` | `F03-AC-03.2` |
| Task | `Fnn-Tnn` | `F03-T02` |
| Decision | `ADR-nnnn` | `ADR-0012` |

Test names carry the AC ID: `F03_AC_03_2_Bob_cannot_delete_alices_favourite`.

## Status
`Draft → Approved → In progress → Done`. Only *Approved* specs are implemented.

## Definition of Done (per task)
- Code is inside the files listed by the task.
- Tests named after the AC pass (or a manual check is recorded in `TRACEABILITY.md`).
- `tasks.md`, `../IMPLEMENTATION-LOG.md` and `TRACEABILITY.md` are updated.

## Index
- [CONSTITUTION](CONSTITUTION.md) · [TRACEABILITY](TRACEABILITY.md) · [Decisions](../decisions/README.md)
- [F01 Auth](F01-auth/spec.md) · [F02 News](F02-news/spec.md) · [F03 Favourites](F03-favorites/spec.md) · [F04 Design tokens](F04-design-tokens/spec.md) · [F05 Web shell](F05-web-shell/spec.md)
