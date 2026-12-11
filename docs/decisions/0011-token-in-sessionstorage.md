# ADR-0011: Token in sessionStorage
Status: Accepted · Date: 2026-12-11

## Decision
Token in sessionStorage.

## Alternatives
Memory only; httpOnly cookie.

## Why
Survives refresh, cleared with the tab. XSS trade-off accepted for the demo.
