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
