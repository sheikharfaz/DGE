# ADR-0017: URL dedupe key keeps non-tracking query parameters
Status: Accepted · Date: 2026-12-11

## Decision
URL dedupe key keeps non-tracking query parameters.

## Alternatives
Drop the whole query (original DATA-SPEC rule).

## Why
Dropping it merges every news.ycombinator.com/item?id=… link into one article. Only utm_*, fbclid, gclid and ref are removed.
