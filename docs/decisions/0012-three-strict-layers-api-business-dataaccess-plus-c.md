# ADR-0012: Three strict layers: Api → Business → DataAccess, plus Contracts
Status: Accepted · Date: 2026-12-11

## Decision
Three strict layers: Api → Business → DataAccess, plus Contracts.

## Alternatives
Single project; Clean Architecture with inverted dependencies.

## Why
Requested N-tier. Repository interfaces live in DataAccess. Architecture tests enforce the direction.
