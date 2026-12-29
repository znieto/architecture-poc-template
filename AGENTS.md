# Development standards

Use .NET 10 and the repository SDK policy. Keep each proof of concept runnable on Windows and Linux. Inspect the nearest implementation and tests before editing. Avoid unrelated refactoring.

## Boundaries

- Domain owns invariants. Keep it independent of other projects, external packages, clocks and I/O.
- Application organizes use cases by feature and owns ports. Reference Domain only.
- Infrastructure implements ports and may reference Application and Domain. Keep vendor types internal.
- API owns HTTP contracts, error handling, telemetry and composition. Use Infrastructure only for registration. Keep endpoints under Api.Endpoints.
- Update dependency tests and record an ADR before changing a boundary. Keep Mermaid diagrams consistent with the code.

## Implementation

- Follow .editorconfig. Use nullable annotations, constructor injection, small cohesive types and the narrowest useful visibility.
- Introduce abstractions only for concrete needs. Avoid generic repositories, speculative base classes and mediator pipelines.
- Pass cancellation tokens to asynchronous I/O. Avoid blocking on tasks. Inject TimeProvider for time-dependent behavior.
- Justify new dependencies. Set versions only in Directory.Packages.props. Run dotnet restore --force-evaluate and review all lock changes.
- Use structured ILogger events and preserve trace context. Never log request bodies, secrets, tokens or personal data. Handle unexpected errors once at the boundary.
- Keep secrets out of Git and Docker builds. Validate configuration and input. Require authorization for sensitive operations. Keep OpenAPI development-only.

## Definition of done

Test business behavior with deterministic unit tests, HTTP behavior with WebApplicationFactory and structural rules with architecture tests. Update README and ADRs for consequential changes. Run these checks from the root and report failures or skipped checks.

```powershell
dotnet restore --locked-mode
dotnet build -c Release --no-restore
dotnet format --verify-no-changes --no-restore
dotnet test -c Release --no-build --collect:"XPlat Code Coverage"
docker build -t architecture-poc:local .
```

## Git

Only commit when explicitly requested. Use Conventional Commits 1.0.0 with a lowercase imperative subject under 72 characters and no trailing period. Use `<type>[optional scope][!]: <description>` and scope when helpful. Use feat for features, fix for defects and docs, refactor, test, perf, build, ci, style, revert or chore as appropriate. For breaking changes include ! and explain the impact in a BREAKING CHANGE: footer. Use separate -m flags for paragraphs.

After changes review the diff and end the response with a copyable suggested commit message covering only the task, one per affected repository. Skip suggestions for already committed changes.
