# ADR-0009: SQLite + Dapper, schema created on startup
Status: Accepted · Date: 2026-12-11

## Decision
SQLite + Dapper, schema created on startup.

## Alternatives
EF Core + migrations.

## Why
Plain SQL is easy to review; one table needs no migrations.
