# .NET 10 architecture PoC template

[![CI](https://github.com/znieto/architecture-poc-template/actions/workflows/ci.yml/badge.svg)](https://github.com/znieto/architecture-poc-template/actions/workflows/ci.yml)

Start a standalone ASP.NET Core experiment with tested dependency boundaries, structured logs and a reproducible build. The sample answers one question. Has a quotation expired at the current UTC time?

```mermaid
flowchart LR
  Client --> API[Minimal API]
  API --> Application[CheckQuotation]
  Application --> Domain[Quotation]
  Application --> Clock[TimeProvider]
  API -. optional export .-> OTLP
```

The sample needs no database, broker or telemetry backend. Infrastructure is reserved for future adapters. See the [architecture diagrams](docs/architecture/overview.md), [decision log](docs/adr/README.md) and [development standards](AGENTS.md).

## Run locally

Install the .NET 10 SDK specified in global.json and open the repository root in VS Code. Run in PowerShell.

```powershell
dotnet restore --locked-mode
dotnet build -c Release --no-restore
dotnet format --verify-no-changes --no-restore
dotnet test -c Release --no-build --collect:"XPlat Code Coverage"
dotnet run --project src/ArchitecturePoc.Api --launch-profile http
```

The xUnit suites cover domain boundaries, use cases, HTTP behavior and project dependencies. Each suite writes Cobertura coverage under its TestResults directory.

In another terminal, try a quotation that expired on 31 January 2000.

```powershell
$base = 'http://localhost:5080'
Invoke-RestMethod "$base/health"
Invoke-RestMethod "$base/quotations/status" -Method Post -ContentType application/json -Body '{"issuedAt":"2000-01-01T00:00:00Z","validityDays":30}'
```

The API accepts 1–90 days. Each day is 24 hours. Expiration includes the deadline. Invalid durations return HTTP 400 with Problem Details. The development OpenAPI document is at [/openapi/v1.json](http://localhost:5080/openapi/v1.json).

## Run with Docker

Use Docker with Linux containers. From the repository root run

```powershell
docker build -t architecture-poc:local .
docker run --rm -p 127.0.0.1:8080:8080 architecture-poc:local
```

Repeat the requests with `$base = 'http://localhost:8080'`. The image runs as a non-root user in Production. OpenAPI is disabled. The health endpoint reports process readiness only.

## Operations and security

Set `OTEL_EXPORTER_OTLP_ENDPOINT` to an accessible collector such as `http://localhost:4317` before startup to export logs, metrics and traces over OTLP. In Docker, use an address reachable from the container. Console logging works independently.

The sample is anonymous and stateless. Keep it local until you configure TLS, authentication and authorization for the intended environment. Keep secrets in user secrets or a runtime secret provider. Never put secrets in source or the build context.

CI checks locked restore with NuGet auditing, compilation, formatting, tests, coverage and container health. For intentional dependency changes, edit Directory.Packages.props, run `dotnet restore --force-evaluate` and review lock file changes.

## Create a new experiment

1. Use **Use this template** on GitHub once the owner has enabled template mode, or copy the source without Git metadata or build outputs.
2. Before building, rename every project directory, project file and solution file containing `ArchitecturePoc`. Replace that token throughout the files, including the Dockerfile and architecture tests. Use a valid C# identifier such as `DemoPoc`.
3. Update the badge, image tags and workflow branch filters for the new repository. Replace the sample documentation with the experiment's question, constraints, results and trade-offs.
4. Run `dotnet restore --force-evaluate`, review the lock files and repeat the local and Docker checks. Each repository maintains its own dependencies.

### Remove the sample

- Delete Domain/Quotation.cs, Application/Features/Quotations, Application/DependencyInjection.cs and Api/Endpoints/QuotationEndpoints.cs from their respective projects.
- In Program.cs remove the Application and Endpoints imports, AddApplication and MapQuotationEndpoints calls.
- Remove QuotationTests.cs and the quotation tests, Status record and unused JSON import from ApiTests.cs. Add tests for the replacement feature.
- Remove the unused DI abstractions package from Application and central versions if no longer needed. Refresh locks and run the checks above. Keep the health and environment tests.

## License

No license has been selected. Choose a license before distributing a derivative template.
