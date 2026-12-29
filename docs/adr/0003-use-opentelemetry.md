# ADR-0003 — Export telemetry through OTLP

## Status

Accepted

## Context

Experiments should run without a monitoring service.

## Decision

Use structured console logging and OpenTelemetry for traces, metrics and logs. Enable export only with a configured endpoint.

## Alternatives considered

Console-only logging loses distributed context across services. Vendor SDKs constrain backend choice.

## Consequences

A collector is optional. Instrumentation adds packages and runtime overhead. Without export, traces and metrics are not persisted.
