# ADR-0001 — Separate the application core

## Status

Accepted

## Context

Independent experiments need enforceable dependency boundaries.

## Decision

Use four assemblies and group use cases by feature. Keep the host as composition root.

## Alternatives considered

A single project reduces setup but relies on convention. One assembly per feature adds overhead.

## Consequences

The core can be tested independently. Small experiments may have an empty Infrastructure project. Remove unused layers when justified and update the rules.
