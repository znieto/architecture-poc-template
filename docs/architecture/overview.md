# Boundaries and runtime behavior

## Permitted project references

```mermaid
flowchart LR
  Api --> Application
  Api -. composition only .-> Infrastructure
  Infrastructure --> Application
  Infrastructure -. optional .-> Domain
  Application --> Domain
```

Infrastructure currently contains no adapter. Add one when a use case needs I/O. Define its port near that use case. Register the implementation in the host and keep vendor-specific types behind the port.

Architecture tests check direct project declarations and compiled assembly references. They also scan endpoint types for Infrastructure dependencies. Imported MSBuild items and dynamic loading require separate review.

## Quotation status

```mermaid
sequenceDiagram
  participant C as Client
  participant E as Endpoint
  participant A as CheckQuotation
  participant Q as Quotation
  C->>E: POST /quotations/status
  alt Invalid timestamp or duration
    E-->>C: 400 Problem Details
  else Valid request
    E->>A: Execute with UTC timestamp and days
    A->>Q: Construct and check at clock time
    Q-->>A: Expiry and status
    A-->>E: QuotationStatus
    E-->>C: 200 JSON
  end
```

## Observability

```mermaid
flowchart LR
  ILogger --> Console
  ILogger --> SDK[OpenTelemetry]
  HTTP[ASP.NET Core requests] --> SDK
  Runtime[Runtime metrics] --> SDK
  SDK -. configured OTLP endpoint .-> Collector
```

Use the service name, assembly version and deployment environment to identify signals. The console uses JSON outside Development. Add outgoing HTTP instrumentation when adding an HTTP client. Review telemetry attributes for sensitive data before exporting.
