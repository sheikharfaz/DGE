# F04: Design token system
Status: Done (approved 2026-12-11) · Decisions: ADR-0014, ADR-0015, ADR-0016

## Goal
All styling flows through three token tiers based on the DGE Abu Dhabi palette: primitives → semantic → component.

## Requirements
### F04-REQ-01 Tokens
- **F04-AC-01.1** Raw colour values exist only in `primitives.css`; lint fails otherwise.
- **F04-AC-01.2** Every semantic text/background pair meets WCAG AA (checked by script).
- **F04-AC-01.3** shadcn variables map to semantic tokens, so primitives need no colour edits.
