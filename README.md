# Atlas — Logistics & Fleet Management System

A cloud-native enterprise SaaS platform for managing vehicles, drivers, deliveries, customers, warehouses, dispatchers, routes, maintenance, inventory movement, and operational analytics.

## Architecture

```
Atlas/
├── backend/                    # .NET 9 Clean Architecture
│   ├── src/Domain/             # Business entities, enums, interfaces
│   ├── src/Application/        # CQRS commands/queries (MediatR)
│   ├── src/Infrastructure/     # EF Core, Identity, JWT
│   └── src/API/                # ASP.NET Core Web API + SignalR
├── frontend/                   # Angular 22 + Material Design
│   ├── src/app/core/           # Services, guards, interceptors, models
│   ├── src/app/layout/         # Shell with sidebar navigation
│   └── src/app/features/       # Feature modules (auth, fleet, dispatch, etc.)
├── docker-compose.yml          # Local dev environment
└── docker-compose.prod.yml     # Production stack
```

## Tech Stack

| Layer | Technology |
|-------|-----------|
| Frontend | Angular 22, Material Design, Signal-based state, Leaflet maps |
| Backend | .NET 9, Clean Architecture, CQRS (MediatR), EF Core |
| Database | PostgreSQL 17 — the only supported EF Core provider |
| Real-time | SignalR (WebSocket), org-scoped groups on `/tracking-hub` |
| Auth | JWT Bearer + ASP.NET Identity |
| Containerization | Docker + Docker Compose |

## Quick Start

### Prerequisites
- .NET 9 SDK
- Node.js 22+ / npm (Angular 22 requires ^20.19 || ^22.12 || ^24)
- Docker & Docker Compose (for PostgreSQL)
- PostgreSQL 17 (or use Docker)

> Install dependencies with `npm ci` (not `npm install`) and never share a
> `node_modules` directory between operating systems — esbuild, rollup and lmdb resolve
> platform-specific native binaries at install time, so a Linux `node_modules` fails on
> Windows with "The package @esbuild/win32-x64 could not be found".

### 1. Start infrastructure

```bash
# There is no Redis service in the compose files (nothing in the code uses Redis yet).
docker compose up -d postgres
```

### 2. Run the backend

```bash
cd backend
dotnet restore
dotnet run --project src/API
# API on http://localhost:8080 — migrations apply automatically at startup.
```

**PostgreSQL is the only supported EF Core provider.** The startup fails fast if
`ConnectionStrings__DefaultConnection` is missing or still the committed placeholder, and
`Database__Provider` accepts only `Postgres`. Migrations
(`backend/src/Infrastructure/Migrations/…_InitialCreate`) are generated for Npgsql —
create new ones the same way:

```bash
dotnet ef migrations add <Name> --project src/Infrastructure --startup-project src/Infrastructure
```

`DateTime` columns are `timestamp without time zone` holding UTC values (Npgsql legacy
timestamp behaviour, enabled in `Program.cs` and the design-time factory) so date-only
JSON from the Angular forms does not become a 500.

Environment variables override `appsettings.json` (see `.env.example`). In Development a
`PlatformOwner` is seeded as `admin@atlas.com` / `Admin123!` — **Development only**: outside
it, seeding needs `Seed__AdminPassword` and otherwise refuses to run, so no host ever
starts with a known operator password.

### 3. Run the frontend

```bash
cd frontend
npm ci
npx ng serve --proxy-config proxy.conf.json
# App on http://localhost:4200, with /api and /tracking-hub proxied to :8080
```

Without `--proxy-config` every API call 404s, because the dev server has no knowledge of
the backend. `./scripts/start-backend.ps1` / `start-frontend.ps1` (or the `.sh` twins) do
both steps from any directory.

### Ports

| Service | URL | Notes |
|---------|-----|-------|
| API | http://localhost:8080 | Swagger UI at `/swagger` (Development only) |
| Health check | http://localhost:8080/health | anonymous, used by the Docker HEALTHCHECK |
| SignalR hub | ws://localhost:8080/tracking-hub | JWT via `access_token` query or header |
| Frontend (dev) | http://localhost:4200 | `ng serve` |
| Frontend (Docker) | http://localhost:8080 | nginx-unprivileged; API bound to loopback |
| PostgreSQL | localhost:5432 (dev) / 5433 (prod host bind) | loopback-only mapping |

## Features

- **Identity & Auth** — JWT authentication, RBAC with 7 roles, MFA-ready
- **Fleet Management** — Vehicle CRUD, GPS tracking, telemetry streaming
- **Driver Management** — Profiles, licensing, certifications, performance scores
- **Dispatch & Deliveries** — Multi-stop routes, real-time status updates, proof of delivery
- **Live Tracking** — Interactive Leaflet map with SignalR WebSocket updates
- **Maintenance** — Work orders, inspections, service scheduling
- **Warehouse** — Inventory management, dock scheduling, shipments
- **Customers** — Account management, delivery addresses, contracts
- **Reports & Analytics** — KPI dashboards, fleet utilization, delivery trends
- **Administration** — User/role management, audit logs, feature flags

## Multi-tenancy

Every business row carries an `OrganizationId`. The tenant is taken **only** from the
authenticated JWT (`OrganizationId` claim → `ICurrentUserService`); request bodies can no
longer select it. Consequences when adding a feature:

- Handlers call `var organizationId = _currentUser.RequireOrganizationId();` and add
  `X.OrganizationId == organizationId` to **every** query, including by-id lookups.
- A cross-tenant id must answer exactly like a missing one (`NotFoundException` → 404), so
  ids are not enumerable across tenants.
- Uniqueness checks (license plate, driver licence number, customer email, warehouse code)
  are scoped to the organization, never global.
- SignalR groups are `fleet-{organizationId}` / `vehicle-{vehicleId}`; `SubscribeToVehicle`
  verifies ownership before joining, and positions are never broadcast to `Clients.All`.

`backend/tests/Atlas.Application.Tests/TenantIsolationTests.cs` is the regression cover —
extend it whenever you add a handler.

## Testing

```bash
dotnet test backend/Atlas.sln                       # xUnit (tests are in the solution)
cd frontend && npm test                             # vitest run
```

Release builds treat warnings as errors (`Directory.Build.props`), so CI fails on a new
warning instead of letting it age.

## API Documentation

Swagger UI available at `http://localhost:8080/swagger` when running in development mode.

## Project Structure

### Backend (Clean Architecture)

```
Domain       → Entities, Enums, Interfaces, Exceptions (no dependencies)
Application  → CQRS Commands/Queries, DTOs, Validators (depends on Domain)
Infrastructure → EF Core DbContext, Repositories, JWT Service (depends on Domain + Application)
API          → Controllers, SignalR Hubs, Middleware (depends on all layers)
```

### Frontend (Feature-based Architecture)

```
core/        → Services, Guards, Interceptors, Models (shared across features)
layout/      → App shell with sidebar navigation and header
features/    → Feature modules (auth, dashboard, fleet, drivers, dispatch, tracking, maintenance, warehouse, customers, reports, admin)
shared/      → Reusable components, directives, pipes
```

## License

MIT
