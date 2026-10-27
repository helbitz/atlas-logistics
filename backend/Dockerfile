# ---- runtime base ----------------------------------------------------------------
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
# curl is only used by HEALTHCHECK; the aspnet runtime image does not ship it.
RUN apt-get update \
    && apt-get install -y --no-install-recommends curl \
    && rm -rf /var/lib/apt/lists/*

# ---- build -----------------------------------------------------------------------
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# Restore from the API project, not Atlas.sln: the test project is excluded by
# .dockerignore, so restoring the solution fails on a missing project file.
# Restoring the csproj first keeps the layer cache warm across source-only changes.
COPY ["src/Domain/Atlas.Domain.csproj", "src/Domain/"]
COPY ["src/Application/Atlas.Application.csproj", "src/Application/"]
COPY ["src/Infrastructure/Atlas.Infrastructure.csproj", "src/Infrastructure/"]
COPY ["src/API/Atlas.API.csproj", "src/API/"]

RUN dotnet restore "src/API/Atlas.API.csproj"

COPY . .
WORKDIR "/src/src/API"
RUN dotnet build "Atlas.API.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "Atlas.API.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# ---- runtime ---------------------------------------------------------------------
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .

# Never run as root: a container escape should not own the host.
RUN addgroup --system --gid 10001 app \
    && adduser --system --uid 10001 --ingroup app app \
    && chown -R app:app /app
USER app

HEALTHCHECK --interval=30s --timeout=5s --start-period=40s --retries=3 \
    CMD curl -fsS http://localhost:8080/health || exit 1

ENTRYPOINT ["dotnet", "Atlas.API.dll"]
