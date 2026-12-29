# ADR-0002 — Centralize package versions

## Status

Accepted

## Context

Seven projects share tools and runtime dependencies.

## Decision

Declare versions in Directory.Packages.props and commit project lock files. Audit the full dependency graph during locked restore.

## Alternatives considered

Per-project versions simplify isolated upgrades but allow drift.

## Consequences

Changes are easy to review centrally. Package upgrades require regenerating and reviewing lock files.
