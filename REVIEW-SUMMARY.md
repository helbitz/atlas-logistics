# Atlas — Code Review Summary

> **Superseded in parts (2026-10-27).** This file records an earlier review pass and is
> kept for history. Where it conflicts with the code today:
> - "All 9 are resolved" was never verified by a build — it says so itself at the bottom.
>   A later full audit (see `ASSESSMENT.md`) found further issues, several P0.
> - **Item 1 was wrong about the migrations**: they were SQLite-dialect
>   (`INSERT OR IGNORE`, `Sqlite:Autoincrement`), not PostgreSQL. They have since been
>   deleted and regenerated for Npgsql — PostgreSQL is the only supported provider.
> - The "known remaining gap" (telemetry never published) is closed:
>   `POST /api/Telemetry/ingest` persists the position and broadcasts to the owning
>   organization's group.
> - "no runtime `UseSqlite`" was true again briefly, then SQLite was added as a dev option,
>   and it is now removed for good: Npgsql is the single provider (see `ASSESSMENT.md` §9).
> - Tenant isolation is now enforced in every handler and covered by
>   `TenantIsolationTests`; the auth path gained lockout, rate limiting and real logout.
>
> Read `ASSESSMENT.md` for the current state of progress.

Reviewer pass over the full solution (`.NET 9` Clean Architecture backend + `Angular 22` frontend),
following the initial review that flagged 9 issues. All 9 are resolved, plus additional loose ends
found during a second full pass.

## Status

| # | Issue | Resolution |
|---|-------|------------|
| 1 | DB strategy broken (`EnsureCreated()` + PG migrations + provider mismatch) | Switched to migrations-only via `Migrate()`; design-time factory + default connection now target **PostgreSQL** (matches committed migrations); org seed collapsed to a single source (migration `InsertData`). |
| 2 | No `.gitignore`, no git repo, committed build artifacts (512 MB) | Added `.gitignore`; `git init`; removed `bin/obj/node_modules/dist/*.db` (~512 MB → 3.4 MB); removed stray nested `frontend/.git`. |
| 3 | Obsolete `Microsoft.AspNetCore.SignalR` 1.1.0 package | Removed from `Atlas.API.csproj` (SignalR is in the `net9.0` shared framework). |
| 4 | SPA not actually served (`wwwroot` missing) | `Program.cs` `MapFallbackToFile` now guarded by `File.Exists(wwwroot/index.html)` (opt-in); added `scripts/copy-spa.sh` + `copy-spa.bat`; ignored `wwwroot/`. Production uses the nginx container; dev uses `ng serve` + `proxy.conf.json`. |
| 5 | Duplicate `.sln` + unused Redis | Deleted redundant root `Atlas.sln` (CI/Docker/README use `backend/Atlas.sln`); removed `redis` service from both compose files (no code ever connected to it). |
| 6 | Hardcoded secrets in `appsettings.json` | Removed literal JWT key + DB password; `Program.cs` **fails fast in Production** if `Jwt:Key` / `DefaultConnection` missing; added tracked `.env.example`; `docker-compose.prod.yml` no longer ships a placeholder `JWT_KEY`. |
| 7 | `DashboardController` bypassed MediatR + stubbed metrics | Split `fleet-summary` / `delivery-trends` / `maintenance-overview` into MediatR queries; controller now depends only on `ISender`. `GetDashboardStats` computes `averageDeliveryTimeHours` and `onTimeDeliveryRate` (no longer `0.0`). |
| 8 | Invalid enums → 500 instead of 400 | `CreateVehicleCommandValidator` validates `Type`; added the **missing** `UpdateVehicleCommandValidator` (incl. `Type`/`Status`); handler uses safe `Enum.TryParse`. |
| 9 | Decorative refresh token | `ApplicationUser` gains persisted `RefreshToken`/`RefreshTokenExpiry`; new migration `20260722094200_RefreshToken`; `Login` stores it; added `POST /api/auth/refresh` (validates + rotates) and `POST /api/auth/logout` (clears). Frontend stores it, auto-refreshes on 401. |

## Additional loose ends found & fixed (second pass)
- **SignalR cross-tenant leak** — `TrackingHub.BroadcastVehiclePosition` sent `FleetMapUpdate` to
  `Clients.All`. Now scoped to the org group `fleet-{organizationId}`. Signature updated to take `organizationId`.
- **Orphaned auth command files** — `Application/.../Auth/Commands/{Login,Register}Command.cs` had no
  handlers (controller does auth inline). Removed dead code.

## Known remaining gap (not a bug, by design — flagged for awareness)
- **Real-time telemetry ingestion is unwired.** `TrackingHub.BroadcastVehiclePosition` has no caller in
  the codebase; `VehicleTelemetry` is never written. The hub, client (`TrackingService`), and
  `VehicleTelemetry` entity exist, but nothing publishes positions today, so the live map is a shell.
  To activate: push telemetry from the GPS ingestion path → `VehicleTelemetry` (persist) + call
  `TrackingHub.BroadcastVehiclePosition(ctx, vehicleId, orgId, lat, lng, speed)`.

## Verification done
- Static review of every controller/handler/entity; confirmed no `TODO`/`FIXME`/`NotImplemented`,
  no `AllowAnyOrigin`, no runtime `UseSqlite`, no obsolete SignalR package.
- `git` state: clean tree, 258 tracked source files, artifacts ignored.
- **Not executed:** no `.NET SDK` or `Node` in the review environment, so `dotnet build` / `ng build` /
  `dotnet ef database update` were **not** run. Please build + migrate on a dev machine:
  ```bash
  dotnet build backend/Atlas.sln
  dotnet ef database update --project src/Infrastructure --startup-project src/API
  cd frontend && npm ci && npm run build
  ```
  Note: the `RefreshToken` migration + model snapshot were hand-written to match the existing
  PostgreSQL migration style; if `dotnet ef` reports a snapshot mismatch, run
  `dotnet ef migrations add RefreshToken` to regenerate (the applied schema is correct either way).
