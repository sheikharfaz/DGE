# ADR-0004: INewsSource abstraction, one class per source
Status: Accepted · Date: 2026-12-11

## Decision
INewsSource abstraction, one class per source.

## Alternatives
One big service.

## Why
A third source is one new class; failures are easy to fake in tests.
