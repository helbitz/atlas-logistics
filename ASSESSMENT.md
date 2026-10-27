# Atlas — Codebase Assessment (2026‑10‑27)

Independent review of the whole repo (backend 112 `.cs` files, frontend 58 source files, CI, Docker,
scripts, docs). Everything marked **[verified]** was re-checked directly in the code or executed on this
machine; the rest is from line-level reading of the files cited.

Scope note: the review was read-only. To make the Angular build run on this Windows box I had to add the
missing **win32** native binaries (`@esbuild/win32-x64`, `@rollup/rollup-win32-x64-msvc`) into
`frontend/node_modules` — a local, untracked install fix, no source change. See §6.4.

---

## 0. Remediation status (same day, after the fix pass)

Sections 3–8 below describe the state **before** the fixes; the table says what happened to each.

| Finding | Status | Where |
|---|---|---|
| Anonymous read side, no tenant scoping (P0) | ✅ Fixed | `ICurrentUserService` + `RequireOrganizationId()`; every Application handler filters by `OrganizationId`; commands no longer accept `OrganizationId` from the body |
| `MapFallbackToFile` + data endpoints anonymous | ✅ Fixed | `FallbackPolicy = RequireAuthenticatedUser` in `Program.cs`; `[Authorize]` on every controller |
| SignalR hub unauthenticated / cross-tenant group | ✅ Fixed | `MapHub().RequireAuthorization()`, org claim → `fleet-{org}`, `SubscribeToVehicle` verifies ownership (`TrackingHub.cs`) |
| Auth: no lockout, no logout, infinite refresh trust | ✅ Fixed | `AuthController` (lockout, `IsActive`, logout revokes), `JwtTokenService` (validated key, lifetimes), Angular single-flight refresh |
| `test-browser.html` with live credentials | ✅ Removed from tracking | still **must** rotate the password and scrub git history |
| Migrations are SQLite-only while prod is Postgres (P0) | ✅ Fixed | Postgres is now the only provider; migrations regenerated for Npgsql (`20261027142757_InitialCreate`), SQLite branch + `PRAGMA` startup hack deleted, demo `SeedData` migration dropped (data seeding lives in code) |
| Dashboard aggregates / N+1 / trends off-by-one | ✅ Fixed | org-scoped server-side aggregates, `GetDeliveryTrendsQuery` ends at today |
| Pagination unbounded | ✅ Fixed | `Pagination.Clamp` / `ApplyPaging` (max 100) in all list queries |
| Angular contract mismatches (status strings, `workOrderNumber`, payload shapes, create-id mapping) | ✅ Fixed | delivery-detail, delivery-list, work-order-list, driver-form, vehicle-form, all create services |
| Blank dashboard charts, map init race, fake map fleet, fake activity rows | ✅ Fixed | `afterRenderEffect` + `viewChild` signals; map loads `/api/vehicles`; real recent deliveries |
| Dead controls / `alert()` / `prompt()` in shipped UI | ✅ Mostly fixed | warehouse + customer + work-order inline create; driver-list dead buttons removed; settings & user-management still use `alert` (stub pages) |
| CI broken (path doubling, `ng lint`, artifact path, npm flag) | ✅ Fixed | `.github/workflows/ci.yml` |
| Tests not in the solution | ✅ Fixed | `Atlas.sln` regenerated (v12 format, Release mappings added) — `dotnet test backend/Atlas.sln` now runs 20 tests |
| Tenant-isolation regression cover | ✅ Added | `TenantIsolationTests.cs` (7 tests) — it caught three unscoped duplicate checks |
| Docker: no `.dockerignore`, root, published Postgres, broken build flags | ✅ Fixed | `.dockerignore` ×2, non-root + HEALTHCHECK Dockerfiles, prod compose hardening |
| Scripts hardcoded to one machine | ✅ Fixed | portable `.sh` + new `.ps1` twins |
| `PLAN.md` / `REVIEW-SUMMARY.md` inaccurate | ✅ Corrected | banners pointing here + fixed setup blocks |
| Audit `UpdatedAt`/`DeletedAt` never stamped, no concurrency tokens, missing FK indexes, weak business keys, EF provider choice, stub pages (settings/users/notifications/inspections/reports), no ESLint | ⛔ Open | §9 |

Verification after the pass: `dotnet build backend/Atlas.sln -c Release` → 0 warnings
(`TreatWarningsAsErrors` is now on for Release), `dotnet test backend/Atlas.sln` → 20/20,
`npx ng build` → exit 0.

---

## 1. Verdict

| Dimension | State |
|---|---|
| Compiles | ✅ Both sides build. Backend: 2 warnings. Frontend: 422 kB initial raw / ~113 kB gzip. |
| Architecture | ✅ Clean Architecture + MediatR CQRS + signal-based Angular is coherent and consistently applied. |
| Feature breadth | ⚠️ Wide but shallow: ~23 pages, **8 fully wired to the API**, 9 partial, 6 stub/mock (see §5.1). |
| Security | ❌ Not deployable. The entire read side of the API is anonymous and **nothing is tenant-scoped**. |
| Data layer | ❌ Only SQLite-flavoured migrations while every deployment target is PostgreSQL 17. |
| Tests | ❌ 9 backend tests + 1 frontend spec; the solution file does not include the test project, so `dotnet test Atlas.sln` runs **zero** tests. |
| Docs | ❌ `PLAN.md` / `REVIEW-SUMMARY.md` are materially inaccurate (§7). Trust this file instead. |

**Progress estimate: ~55% of an MVP.** The scaffold, domain model and CRUD plumbing are genuinely done,
but the product cannot be exposed to two customers today: one tenant can read another's data without a
password, and the production database cannot be created from migrations.

---

## 2. Verified state (executed)

| Check | Command | Result |
|---|---|---|
| Backend build | `dotnet build backend/Atlas.sln` | ✅ succeeded — `CS8604` `JwtTokenService.cs:23`, `CS9113` `AuditLogController.cs:13` **[verified]** |
| Backend tests | `dotnet test backend/tests/Atlas.Application.Tests/Atlas.Application.Tests.csproj` | ✅ 9 passed, 0 failed **[verified]** |
| Tests via solution | `dotnet test backend/Atlas.sln` | ⚠️ "All projects are up-to-date for restore" → **0 tests executed**; `Atlas.sln` lists only Domain/Application/Infrastructure/API **[verified]** |
| Frontend build | `npx ng build` | ✅ `Application bundle generation complete` after the node_modules fix **[verified]** |
| Frontend tests | `vitest run` (config `include: src/**/*.spec.ts`) | ⚠️ exactly 1 spec: `core/util/geo.util.spec.ts` **[verified]** |
| Empty scaffolding | `backend/tests/Unit`, `backend/tests/Integration` | ⚠️ both directories empty, no `.csproj` **[verified]** |
| `lint` target | `frontend/angular.json` | ⚠️ `architect` contains only `build` — no `lint`, no `test` target; no `@angular-eslint/*` in `package.json` **[verified]** |
| Migration provider | grep of `Migrations/*.cs` | ⚠️ 41 hits for `Sqlite:Autoincrement` / `INSERT OR IGNORE` / backtick identifiers **[verified]** |

---

## 3. P0 — fix before the app is reachable by anyone else

### 3.1 The read side of the API is anonymous **[verified by grep]**
| Controller | Endpoints | Auth today |
|---|---|---|
| `DashboardController.cs:17,25,33,45,53,63` | stats, delivery-trends(+chart), fleet-summary(+chart), maintenance-overview | `[AllowAnonymous]` ×6 |
| `DeliveriesController.cs:18,27,35` | list, `tracking/{n}`, `{id}` | `[AllowAnonymous]` ×3 |
| `VehiclesController.cs:17,25` | list, `{id}` | `[AllowAnonymous]` ×2 |
| `DriversController.cs:14,21` | list, `{id}` | **no attribute** → anonymous |
| `CustomersController.cs:14,21` | list, `{id}` | **no attribute** |
| `WarehousesController.cs:15,22,29` | list, `{id}`, `{id}/inventory` | **no attribute** |
| `MaintenanceController.cs:13` | GET work orders | **no attribute** |
| `AuditLogController.cs:12` | GET audit log | `[Authorize]`, no role → any self-registered `Customer` reads every tenant's audit rows |

There is no fallback authorization policy (`Program.cs:57-61` only registers per-role policies), so "no
attribute" means anonymous. Net effect: an unauthenticated client can list every vehicle (incl. live GPS),
every delivery with recipient names/phones/addresses, every driver (license number, DOB), the whole
customer book, warehouses, inventory and the global audit trail.

**Fix:** class-level `[Authorize]` on every controller +
`options.FallbackPolicy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build();` and delete
every `[AllowAnonymous]` that is not a genuine public endpoint (arguably only `tracking/{n}`, and that one
should also be rate-limited).

### 3.2 Multi-tenancy does not exist **[verified structurally]**
* No `ICurrentUserService` / caller-org abstraction anywhere — `Application/Interfaces` contains only
  `IApplicationDbContext.cs`, so handlers *cannot* know who is calling.
* Every `Create*Command` takes `long OrganizationId = 0` **from the JSON body**
  (`CreateVehicleCommand.cs:66`, `CreateDeliveryCommand.cs:54`, `CreateDriverCommand.cs:59`,
  `CreateCustomerCommand.cs:54`, `CreateWarehouseCommand.cs:59`, `CreateWorkOrderCommand.cs:51`) and
  controllers bind the command with `[FromBody]`.
* No read or mutation predicate contains `OrganizationId ==` : `UpdateVehicleCommand.cs:61`,
  `DeleteVehicleCommand.cs:20`, `UpdateDeliveryStatusCommand.cs:21`,
  `IngestVehicleTelemetryCommand.cs:54`, and all list/detail/dashboard queries.
* `ApplicationDbContext.OnModelCreating` (`:58-71`) has soft-delete filters only — **no** org filter.
* `Program.cs:160` and `AuthController.cs:119` hardcode `OrganizationId = 1`.
* `TrackingHub.cs:11` `SubscribeToVehicle` joins `vehicle-{id}` with no ownership check (the JWT-derived
  `fleet-{orgId}` group at `:19-24` is the one thing done right).

**Fix (one change closes ~20 findings):** add `ICurrentUserService` (claims → `OrganizationId`), register it
in Application, inject it into every handler, and add a *second* global query filter combining soft-delete +
`OrganizationId` in the DbContext. Remove `OrganizationId` from all command/DTO inputs. Then delete the
SQLite "schema fix" block and the hardcoded org-1 seeding.

### 3.3 The database cannot be created on PostgreSQL **[verified]**
`DependencyInjection.cs:22-31` auto-selects the provider from the connection string (`Data Source=` →
SQLite, else Npgsql), while the **only** migration set is SQLite-generated:
`20260801173437_InitialCreate.cs:19` `.Annotation("Sqlite:Autoincrement", true)`, and
`20260801181942_SeedData.cs:14+` raw `` INSERT OR IGNORE INTO `Vehicles` `` — SQLite/MySQL syntax that
Npgsql will reject. Meanwhile `docker-compose.prod.yml` runs Postgres 17 and
`DesignTimeDbContextFactory.cs:12` defaults to Npgsql, so a *new* `dotnet ef migrations add` regenerates a
different snapshot than the one committed. `ApplicationUser.OrganizationId` is `long?` in code but NOT NULL
in the snapshot — a pending, un-generated model change that `Program.cs:243-296` papers over by **dropping
and rebuilding `AspNetUsers` on every SQLite startup**.

**Fix:** pick Postgres as the single provider; delete the SQLite branch and the runtime `PRAGMA` hack;
regenerate `InitialCreate` + `SeedData` with Npgsql (data seeding belongs in `HasData`, not raw SQL); add
the missing nullability migration. Also move `Database.Migrate()` **before** all seeding
(`Program.cs:228` runs after the seed blocks at `:107-226` → on a fresh DB every seed throws into a
swallowed `catch`, so the first run produces an empty database with no admin) and stop swallowing
migration failures (`:237-241`).

### 3.4 Real credentials committed **[verified]**
`test-browser.html:22` and `:33` contain `damail@gmail.com` / `Test!6008` (plus `Pass1234!` at `:45`,
`:57`) and the file is tracked in git (commit `525682f`). **Delete the file, rotate that account's
password, and scrub the history** (`git filter-repo`) if the repo is ever shared. Also seed the admin only
outside Production (`Program.cs:148-165`) and set `Admin123!` from configuration.

### 3.5 Auth hardening (small, high leverage)
* `AuthController.cs:34` uses `CheckPasswordAsync` — Identity lockout (`AccessFailedCount`, `LockoutEnd`)
  is never applied; no rate limiting on `/login` or `/register`.
* Access token lifetime 8 h with no revocation path (`JwtTokenService.cs:33`); `expiresAt` is duplicated in
  `AuthController.cs:56,88`.
* `AuthService.logout()` (`auth.service.ts:103-111`) never calls the existing `POST /api/auth/logout`, so a
  stolen refresh token survives sign-out; and `Logout` is `[Authorize]`, so it cannot be called once the
  access token expires (`AuthController.cs:94`).
* Tokens live in `localStorage` (XSS-readable). Accept consciously or move the refresh token to an
  `HttpOnly; SameSite=Strict` cookie.
* Public `/register` silently creates org-1 `Customer` users and echoes Identity errors
  (`already taken`) → user enumeration.
* `AuditLogMiddleware` is registered before `UseAuthentication` (`Program.cs:318` vs `:320`) and reads the
  `"sub"` claim while the token emits `nameid` → **every audit row has `UserId = null`**; the
  fire-and-forget `SaveChangesAsync()` on a scoped context also floods the DB for unauthenticated
  `/api/auth/*` calls.

---

## 4. P1 — user-visible features that are broken today

| # | Where | Symptom | Fix |
|---|---|---|---|
| 1 | `delivery-detail.component.html:17-21` → `DeliveriesController.cs:58` | Status dropdown posts `"Pending"`/`"In Transit"` into `record UpdateDeliveryStatusRequest(DeliveryStatus NewStatus)`; `AddControllers()` has no `JsonStringEnumConverter` → **every status update is a 400** **[verified]** | Register `JsonStringEnumConverter` (or send enum numbers) **and** use `InTransit` |
| 2 | `driver-form.component.ts:20-25` | Payload `{employeeNumber, firstName, lastName, licenseNumber, licenseClass, status}`; `CreateDriverCommand` requires `Email`, `Phone`, `LicenseIssuedDate`, `LicenseExpiryDate`, `DateOfBirth` → **driver creation always fails validation** **[verified]** | Send the real command shape; drop the two fields the API ignores |
| 3 | `vehicle-form.component.ts:23-25` + `app.routes.ts:29` | The `:id/edit` route reuses the create component, never loads the vehicle and always POSTs a create → **editing duplicates a vehicle** **[verified]** | Read the route param, `GET` + `PUT` when editing |
| 4 | `tracking-map.component.ts:105-106` | `startConnection()` is `async` but `onFleetUpdate()` runs immediately; `_connection` is still `null` → the `FleetMapUpdate` handler never registers → **live tracking never works** **[verified: code shape]** | `await` the connection (or expose the promise) before subscribing |
| 5 | `tracking-map.component.ts:37-39` | Map is seeded with a hardcoded demo fleet `TRK-001/VAN-003/TRK-007`; `/api/vehicles` is never called **[verified]** | Load the real fleet; keep the simulator behind a dev flag (`:143` posts fabricated GPS in the shipped page) |
| 6 | `dashboard.component.ts:54` + `dashboard.component.html:22,33,42` | Canvases live inside the `else` branch of `*ngIf="loading"`, so `ViewChild` is `undefined` when the charts are drawn once in `ngAfterViewInit` → **both dashboard charts stay blank** **[verified: template]** | Redraw from an `afterEffect` keyed on the data signals |
| 7 | `maintenance.service.ts:5` vs `GetWorkOrdersQuery.cs:15` | Model field `number` vs serialized `workOrderNumber` → blank work-order key column and a broken `trackBy` **[verified]** | Rename to `workOrderNumber` |
| 8 | `error.interceptor.ts:11-30` | Every 401 starts its own `auth.refresh()`; the backend rotates the refresh token per use (`AuthController.cs:73-76`) → N parallel requests = N refreshes = the loser gets 401 → `logout()` + hard redirect. Returning bare `of()` also leaves `firstValueFrom` callers hanging with `EmptyError` | Single-flight the refresh + replay the queue; `throwError` instead of `of()` |
| 9 | `delivery-list.component.html:12` | Status `<mat-select>` has no `(selectionChange)` and its value `"In Transit"` cannot match `Status.ToString()=="InTransit"` (`GetDeliveriesQuery.cs:36`) | Wire the event, use enum names |
| 10 | `driver-list.component.ts:39`, `work-order-list.component.ts:34` | Colour keys `'On Duty'`, `'In Progress'` vs backend `OnDuty`, `InProgress` → every badge renders grey | Use enum names |
| 11 | `vehicle.service.ts:26` (same in driver/customer/warehouse) | Maps `res.data.vehicleId`, controllers return `{success, vehicleId}` top-level → id is always `undefined` | Map the top-level property |
| 12 | `unauthorized.component.ts:11` | `routerLink` used but only `CommonModule` imported → "Go to dashboard" is inert | Import `RouterLink` |

---

## 5. P2 — quality, ops and the "looks done, isn't" surface

### 5.1 Page reality
| Route | Status | Evidence |
|---|---|---|
| `/auth/login`, `/auth/register` | ✅ wired | real POSTs, real error state |
| `/fleet/vehicles`, `/warehouse/:id/inventory`, `/dispatch/deliveries/new`, `/audit-log` | ✅ wired | real list/create; audit log has **no sidebar link** |
| `/dashboard` | ⚠️ partial | KPIs real; charts blank (#4.6); "Recent Activity" is `*ngFor="let _ of [1,2,3,4,5]"` (`html:58`) **[verified]** |
| `/fleet/vehicles/:id/edit` | ❌ stub | creates duplicates (#4.3) |
| `/drivers`, `/dispatch/deliveries`, `/warehouse`, `/customers`, `/reports` | ⚠️ partial | read-only; dead buttons: driver edit/delete, "Add Customer" → missing `/customers/new` route, "Add Warehouse" self-links, 6× "Generate Report" with no handler |
| `/dispatch/deliveries/:id` | ⚠️ partial | status PATCH 400s; add/remove stop is local-only with a success toast |
| `/maintenance/work-orders` | ⚠️ partial | create is `createDemo()` — hardcoded `vehicleId: 1`, "Oil Change", `alert()` |
| `/maintenance/inspections` | ❌ stub | hardcoded "No inspections recorded yet", no service |
| `/admin/settings` | ❌ stub | Save → `alert('Settings saved locally for now.')` |
| `/admin/users` | ❌ mock | renders only the current user; role/status edits mutate a local array |
| `/notifications` | ❌ mock | in-memory 4.5 s toast buffer |
| `/tracking` | ❌ mock | demo fleet + handler never attaches |

### 5.2 CI is red as committed
`.github/workflows/ci.yml`:
* `:25-26` `dotnet restore backend/Atlas.sln` **with** `working-directory: ./backend` → looks for
  `backend/backend/Atlas.sln` → the backend job fails on step 1 **[verified by reading both paths]**.
* `:35,41` publishes to `./publish` but uploads `backend/publish` → artifact step fails.
* `:60` `npx ng lint` → no `lint` target in `angular.json`, no ESLint package **[verified]**.
* `:63` `npm test` works (1 spec), but `npm run build --configuration production` passes the flag to npm,
  not to `ng` — prod only builds by accident of `defaultConfiguration`.
* Nothing runs EF migration/`migrations has-pending-model-changes` validation, which is why §3.3 survived.

### 5.3 Containers & scripts
* No `.dockerignore` anywhere (checked the whole tree). `frontend/Dockerfile:5` `COPY . .` **after**
  `npm ci`, so a host `node_modules` (Windows, as it is here) lands in the Linux image. Same for
  `backend/Dockerfile:18` (`obj/`, `appsettings.json`).
* No `USER` / `HEALTHCHECK` in either Dockerfile; `nginx:alpine` unpinned; `docker-compose.prod.yml:12-13`
  publishes Postgres 5432 to the host in production and no TLS is configured.
* `scripts/start-backend.sh`, `start-frontend.sh`, `run-backend.sh` hardcode `/mnt/c/Users/PC/...` and
  `/home/eranh/.dotnet/dotnet`; no `.bat` equivalents. README tells users `docker compose up -d postgres
  redis` — **Redis exists in neither compose file** (removed earlier), so the documented command fails.

### 5.4 Build reproducibility
`frontend/package.json` pins `"optionalDependencies": { "@esbuild/linux-x64": "^0.28.1" }` and
`allowScripts` for Linux builds; the installed tree contained **only** `@esbuild/linux-x64`,
`@rollup/rollup-linux-x64-gnu/musl`. Consequence: on Windows `ng build` aborts with
*"The package "@esbuild/win32-x64" could not be found"*, then
*"Cannot find module @rollup/rollup-win32-x64-msvc"*; `dist/` was 2 months stale. This is also the npm
optional-dependency bug (npm/cli#4828): the lockfile is fine, the installed tree is not. `npm ci` on each
platform is the fix — and the platform pin should go.

### 5.5 Backend quality
* Pagination is unclamped on every list query (`PageSize = 0` → `(int)Infinity` pages; `pageSize = 1e6`
  dumps the table; `pageNumber = 0` → `Skip(-20)`).
* Business keys from `new Random().Next(10000, 99999)` against a **unique** `TrackingNumber` index
  (`CreateDeliveryCommand.cs:41`, also driver/work-order numbers) → intermittent `DbUpdateException` 500s.
* `GetDeliveryTrendsQuery.cs:27-32`: `startDate` keeps the clock time and `Range(0, Days)` never charts
  today; a negative `Days` throws.
* Dashboard aggregates materialise the whole `Deliveries` table into memory
  (`GetDashboardStatsQuery.cs:50`).
* Audit fields `UpdatedAt`/`UpdatedBy` and `DeletedAt` are never written (no `SaveChanges` override);
  `LoggingBehavior` is never registered (`DependencyInjection.cs:17`).
* No concurrency tokens; no FKs from `Deliveries` to `Customers`/`Vehicles`/`Routes`; no index on
  `OrganizationId` on the 12 tenant tables; `(OrganizationId, LicensePlate)` is **not** unique despite the
  duplicate-plate risk.
* String statuses / magic ints on `DeliveryStop`, `Route`, `DockSchedule`, `Geofence`, `Delivery.Priority`
  while the rest of the model uses enums.
* `CreateVehicleCommand.cs:60` `Enum.Parse` throws for an empty `Type` (validator `.When` skips blanks) →
  500 instead of 400.
* `Domain.csproj:9` references `Microsoft.AspNetCore.Identity.EntityFrameworkCore`, pulling EF Core into the
  innermost layer — use `Microsoft.Extensions.Identity.Stores`.
* No `Directory.Build.props`, no analyzers, no `TreatWarningsAsErrors` (which is why `CS8604` survives).
* `AuditLogController` injects an unused `ISender` (the `CS9113` warning) and queries the DbContext
  directly — the only controller that bypasses CQRS.

---

## 6. Tasks left (what "done" still means)

### 6.1 From `PLAN.md`'s own list — corrected
| Claimed remaining | Actual state |
|---|---|
| Real GPS ingestion beyond dev simulation | Backend ingest **does** exist (`TelemetryController` → `IngestVehicleTelemetryCommand` → hub broadcast); what's missing is a device-auth path and trust boundaries. `REVIEW-SUMMARY.md:28-32` says telemetry is "unwired" — stale. |
| Settings persistence to backend | Not started (needs a `PATCH /api/users/me` endpoint that doesn't exist yet) |
| Expanded test coverage | Not started (9 + 1 tests) |
| Multi-org onboarding | Not started — blocked by §3.2; there is exactly one org today |
| Audit log viewer UI | **Exists** (`features/admin/audit-log.component.ts`) but is orphaned: no sidebar link, raw `HttpClient` inline, `any` types, no role gate |
| Report export (PDF/Excel) | Not started |
| Mobile-responsive map | Not started |

### 6.2 Not in PLAN.md but required
1. Tenant isolation workstream (§3.2) — `ICurrentUserService`, org query filters, org claim validation, hub
   group checks, plus a test that proves cross-tenant reads 404.
2. Postgres migration regeneration + migrate-before-seed + fail-fast (§3.3).
3. Authorization attributes + fallback policy + audit-log role gate (§3.1).
4. Contract layer: `JsonStringEnumConverter`, DTO/codegen, pagination clamps, `ProblemDetails` for
   validation errors.
5. Frontend defects §4.1–§4.12 (≈3–4 days).
6. The 6 stub/mock pages: settings (needs a backend endpoint), users & roles (needs user-management
   endpoints — none exist today), notifications (needs a notifications table + API), inspections, reports
   generation, work-order/driver/customer/warehouse create-edit dialogs.
7. CI fixes + real test gates + ESLint + `ng lint` target + Docker `.dockerignore` + non-root images +
   healthchecks + `/health` endpoint (`Microsoft.AspNetCore.Diagnostics.HealthChecks`).
8. Scripts rewrite (relative paths, `.ps1`/`.bat` pairs) and README correction (Redis, ports 5100 vs 8080,
   `npm ci`).

---

## 7. Suggested sequence

1. **Day 1 — stop the bleeding (small diff, huge risk reduction).** Delete `test-browser.html` + rotate the
   credential; `[Authorize]` everywhere + fallback policy; drop the six `[AllowAnonymous]`; role-gate
   `AuditLogController`; clamp pagination.
2. **Day 2–4 — tenant isolation.** `ICurrentUserService` → org into every handler → DbContext org filter →
   remove `OrganizationId` from inputs → hub ownership check → integration test asserting tenant A cannot see
   tenant B (this is also the first real integration test; use `WebApplicationFactory` +
   `Testcontainers.PostgreSql`).
3. **Day 5–6 — data layer truth.** Single Npgsql provider, regenerate both migrations, migrate-then-seed,
   delete the `PRAGMA` hack and the SQLite branch, add `OrganizationId` indexes, FKs, unique constraints,
   concurrency tokens.
4. **Week 2 — contracts + the 12 frontend defects**, then the stub pages in the order
   settings → users → notifications → inspections → reports export.
5. **Week 2 — engineering hygiene.** CI fixes (paths, lint, test gates, migration validation),
   `Directory.Build.props` with warnings-as-errors, ESLint, `.dockerignore`, non-root images, healthchecks,
   scripts rewrite, docs rewrite.

### Cheap wins worth doing immediately
* Register `JsonStringEnumConverter` → kills 3 defects at once (§4.1, §4.9, status badges).
* One `PagedQuery` base record with `Math.Clamp(pageSize, 1, 100)` → kills 7 findings.
* `SaveChanges` override stamping `UpdatedAt`/`DeletedAt` + a `DomainException`-mapped
  `NotFoundException` → audit trail and correct 404s for free.
* Generate TypeScript models from Swashbuckle (`openapi-typescript`) → ends frontend/backend DTO drift
  permanently.
* Add the two test projects to `Atlas.sln` and point CI at the sln, so "tests pass" means something.
* Replace the 4 demo/mock pages with honest empty states until their APIs exist — a blank-looking dashboard
  is safer than a fake one.

---

## 8. Things genuinely done well (keep them)
* Clean Architecture boundaries and a consistent MediatR feature folder convention; queries project to
  record DTOs in SQL, `AsNoTracking` on reads, `…Async` everywhere with `CancellationToken` propagated
  (no `*.Result`/`.Wait()` anywhere in Application).
* Soft delete implemented once in the DbContext with parent/child filter pairing; delivery status
  transitions are whitelist-guarded with idempotent timestamps.
* SignalR is org-scoped by JWT claim, requires authorization at both the hub and the mapped path, and never
  uses `Clients.All`; nginx proxies `/tracking-hub` with the correct WebSocket upgrade.
* `ExceptionHandlingMiddleware` maps `NotFoundException`/`DomainException` to 404/400 and never leaks stack
  traces; JWT key/connection string fail fast in Production with a length check.
* Frontend is fully lazy, standalone, functional guards/interceptors, `{success,data}` envelope handled
  consistently, `ng build` clean, dashboard/auth DTO shapes match the backend exactly.

---

## 9. What is left, in order

1. ~~**Decide the EF Core provider story (blocking).**~~ **Done (2026-10-27).** PostgreSQL is the single
   provider: the two SQLite migrations and their snapshot are gone, one Npgsql `InitialCreate`
   (26 tables, 15 FKs, 20 indexes) replaces them, `UseSqlite`/`SqliteConnection`/the `PRAGMA` table rebuild
   are deleted, and the fabricated `SeedData` rows were dropped rather than translated (organization, roles
   and the first operator are seeded idempotently in code, and the organization seed now resyncs the
   PostgreSQL identity sequence after inserting Id 1). `DateTime` maps to `timestamp without time zone`
   under Npgsql's legacy timestamp switch so date-only JSON posts work. Verified with
   `dotnet ef migrations script --idempotent`: 27 `CREATE TABLE`s, no `INSERT OR IGNORE`, no backticks.
   Still worth doing here: the schema lacks `OrganizationId` indexes and several FK/unique constraints.
2. **Rotate the leaked credentials.** `test-browser.html` is untracked now, but `damail@gmail.com` /
   `Test!6008` are in git history and, worse, are a real account.
3. ~~**Concurrency & audit completeness.**~~ **Done (2026-10-27).** `ApplicationDbContext` overrides
   `SaveChanges`/`SaveChangesAsync` to stamp `CreatedAt`/`UpdatedAt`/`DeletedAt` and the acting user
   (`CreatedBy`/`UpdatedBy`) — previously those columns existed and were mostly null. Delivery, WorkOrder,
   DriverProfile, Customer and Warehouse use PostgreSQL's `xmin` as an optimistic concurrency token, and
   `DbUpdateConcurrencyException` maps to `409 CONCURRENCY_CONFLICT`. `Vehicle` is excluded on purpose:
   telemetry writes that row on every GPS ping and a routine position update must not become a conflict.
   `AuditLog` retention (rows never expire) is still open — it needs a cleanup job and a retention policy.
4. ~~**Schema integrity.**~~ **Done (2026-10-27).** `OrganizationId` is indexed on every tenant table;
   license plate, VIN, driving licence, employee number, customer email, warehouse code, tracking number
   and work-order number are unique **per organization** with `WHERE "IsDeleted" = FALSE` filters, and
   `DeliveryStops(DeliveryId, StopSequence)` is unique. Business keys come from `BusinessKey.Create`
   (CSPRNG, transcribable alphabet) instead of `new Random()`. Verified against the generated DDL:
   38 indexes, 8 filtered unique, no `xmin` column (system column).
5. ~~**Stub pages that look finished.**~~ **Split into done / still open.** Settings now writes through
   `PUT /api/users/me`; Inspections lists real records from the new
   `GET /api/maintenance/inspections`; Users & Roles and the Reports catalogue say what is missing instead
   of faking it (`alert('saved')` and the inert *Generate Report* buttons are gone). Still preview-only:
   user administration and anything notification-related — those need real endpoints first.
6. **Missing API surface.** Driver update/delete and delivery-stop CRUD now exist
   (`PUT/DELETE /api/drivers/{id}`, `GET/POST /api/deliveries/{id}/stops`,
   `PUT/DELETE /api/deliveries/{deliveryId}/stops/{stopId}`) and the Angular screens use them.
   Still absent, with the UI pointing at the gap instead of faking it: warehouse and customer
   update/delete, organization management, user/role administration, a notifications API, file and
   proof-of-delivery upload (no blob storage anywhere), and any report generator behind the Reports
   catalogue.
7. **Quality gates.** No linter or formatter gate on either side (CI's `ng lint` step was removed rather
   than faked). Prettier is already a devDependency, so the frontend half is one commit away: run
   `npx prettier --write .` once, then gate with `npx prettier --check .` in CI — it is not gated now
   because the repo is unformatted and that would fail every run. Backend analyzers are on and Release
   treats warnings as errors. The frontend still has one spec file (`geo.util.spec.ts`, 5 tests); vitest
   runs on Windows after `npm ci`. There are no integration tests: the tenant boundary is covered at the
   handler level only, and `WebApplicationFactory` + Testcontainers (Postgres) would cover it end to end,
   including the `xmin` conflict and the filtered unique indexes that InMemory cannot express.
   No coverage threshold is configured.
   Vitest also cannot instantiate anything Angular: `vitest.config.ts` runs plain `.spec.ts` files in
   jsdom without the Angular plugin, so `TestBed` throws "Need to call TestBed.initTestEnvironment()
   first" (verified by trying). That is why the create-response convention — the top-level id two
   services used to unwrap wrongly — is not pinned by a test: a service spec needs
   `@analogjs/vitest-angular` (or the integration suite above) first, and adding a toolchain dependency
   is a decision, not a fix.
8. ~~**Local dev environment.**~~ **Done.** `npm ci` on Windows works; vitest and `ng build` both run.
   `node_modules` is still per-platform — run `npm ci` after switching OS, not just after pulling.
9. **The InMemory provider hides translation errors.** Three create handlers checked uniqueness with
   `string.Equals(column, value, StringComparison.OrdinalIgnoreCase)` inside `AnyAsync`. EF Core has no SQL
   translation for the three-argument overload: on PostgreSQL every vehicle, customer and driver create
   would have thrown `InvalidOperationException: could not be translated`, while the InMemory-based unit
   tests evaluated the delegate in memory and stayed green. They now compare `column.ToLower() == value.ToLower()`
   (translates to `lower(x) = lower(y)`). Two rules follow from this: business-key comparisons in queries
   must use only translatable members, and the real fix is the integration test in item 7 — a provider
   that speaks the production dialect. Related, deliberately accepted: the app's uniqueness checks are
   case-insensitive while the PostgreSQL unique indexes are case-sensitive, so the application is the
   stricter of the two (it can reject a case-variant the index would have allowed, never the reverse).
10. **Watch for fields that are validated and then thrown away.** `CreateDriverCommand` required a first
    name, last name, email and phone, validated all four (email format included) and then built the
    `DriverProfile` without any of them — the entity had no such columns. The API answered `201`, the form
    reported success, and the driver list could not display a name, because `DriverDto` had none to project
    either. `DriverProfile` now carries `FirstName`/`LastName`/`Email`/`Phone` (plus a computed `FullName`),
    both driver DTOs return them, `PUT` updates them, and a test pins that what the form asks for reaches a
    column. The audit is not finished: check every request field of every command against the entity it
    claims to fill — for each one, where does the value end up?
