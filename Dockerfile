FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /source
COPY global.json Directory.*.props ./
COPY src/ArchitecturePoc.Domain/ArchitecturePoc.Domain.csproj src/ArchitecturePoc.Domain/packages.lock.json src/ArchitecturePoc.Domain/
COPY src/ArchitecturePoc.Application/ArchitecturePoc.Application.csproj src/ArchitecturePoc.Application/packages.lock.json src/ArchitecturePoc.Application/
COPY src/ArchitecturePoc.Infrastructure/ArchitecturePoc.Infrastructure.csproj src/ArchitecturePoc.Infrastructure/packages.lock.json src/ArchitecturePoc.Infrastructure/
COPY src/ArchitecturePoc.Api/ArchitecturePoc.Api.csproj src/ArchitecturePoc.Api/packages.lock.json src/ArchitecturePoc.Api/
RUN dotnet restore src/ArchitecturePoc.Api --locked-mode
COPY src/ src/
RUN dotnet publish src/ArchitecturePoc.Api -c Release --no-restore -o /app

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "ArchitecturePoc.Api.dll"]
