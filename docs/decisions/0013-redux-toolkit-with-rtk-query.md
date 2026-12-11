# ADR-0013: Redux Toolkit with RTK Query
Status: Accepted · Date: 2026-12-11

## Decision
Redux Toolkit with RTK Query.

## Alternatives
React Context + hand-written fetch.

## Why
Requested. RTK Query owns server data; the only slice is auth. Supersedes the earlier 'Context is enough' choice.
