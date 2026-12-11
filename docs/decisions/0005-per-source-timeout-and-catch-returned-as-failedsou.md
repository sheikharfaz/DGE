# ADR-0005: Per-source timeout and catch, returned as failedSources
Status: Accepted · Date: 2026-12-11

## Decision
Per-source timeout and catch, returned as failedSources.

## Alternatives
Polly; letting exceptions bubble.

## Why
Meets partial-failure with no extra dependency.
