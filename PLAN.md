# Atlas — Repo Overview & Plan

> **Read with care (2026-10-27).** Several "Completed"/"wired" lines below describe UI that
> talks to the API but does nothing the backend can act on: the user-management page
> toggles state in the browser only (no users API exists), settings are localStorage-only,
> and notifications/inspections/reports pages are placeholders. `ASSESSMENT.md` holds the
> audited page-by-page status. The "Running" block at the bottom was also wrong about the
> dev proxy and EF provider — README is now the source of truth for setup.


## What this is
Atlas — a cloud-native logistics & fleet management SaaS. Backend is .NET 9 Clean Architecture
(Domain / Application / Infrastructure / API) using MediatR, EF Core, ASP.NET Identity + JWT,
SignalR. Frontend is Angular 22 + Material + Leaflet with signal-based state.

## Architecture (clean)
```
backend/src/Domain      entities, enums, exceptions (no deps)
backend/src/Application CQRS commands/queries, DTOs, validators (MediatR)
backend/src/Infrastructure EF Core DbContext, Identity, JWT, migrations
backend/src/API         controllers, SignalR hubs, middleware
frontend/src/core       services, guards, interceptors, models
frontend/src/layout     shell + sidebar nav
frontend/src/features   auth, dashboard, fleet, drivers, dispatch, tracking, maintenance, warehouse, customers, reports, admin
```

## What was broken (fixes applied)
1. Backend startup: identity seeding now runs before migrations.
2. Secrets: JWT key + DB connection externalized; fails fast in Production.
3. SignalR: broadcasts are org-scoped (`fleet-{orgId}`), not `Clients.All`.
4. Refresh tokens: persisted, rotated, validated; frontend auto-refreshes on 401.
5. Interceptor: RxJS typing fixed for silent token refresh.
6. Layout: uses injected AuthService (no second instance).
7. Role guard: `roleDataGuard` now protects reports/admin routes; unauthorized page added.
8. Dashboard: real MediatR queries; chart endpoints added.
9. Real-time: telemetry ingest endpoint + SignalR broadcast wired.
10. Build hygiene: .gitignore, artifacts removed, duplicate .sln removed.
11. Frontend build compiles cleanly (`ng build` passes).
12. Delivery detail page wired to real Delivery model with status update control.
13. Reports page wired to live dashboard trend/fleet endpoints and renders real Canvas charts.
14. Settings page wired to AuthService; email persisted to localStorage.
15. User management page wired with role toggle and active/inactive toggle (client-side).
16. Notification center page added, NotificationService wired throughout app.
17. Delivery form wired to real customer API and creates deliveries via POST.
18. Warehouse list wired to real WarehouseApi and paginates/search.
19. Inventory list wired to real InventoryApi with add/delete/edit.
20. Maintenance work-order list wired to real WorkOrderApi; HTML fixed to match component.
21. Work orders use `createWorkOrder` with real POST (not just demo-alert).
22. Custom ChartService using Canvas 2D API — zero chart-library compile issues, real line + doughnut rendering.
23. Dashboard chart canvases use real `trendCanvas`/`fleetCanvas` references and ChartService draw calls.
24. Search bar in layout wired to `quickJump` for rapid navigation.
25. `roleDataGuard` exported as `CanActivateFn` and used in routes.

## Features completed
- Auth (login/register/logout/refresh) with role-based access.
- Fleet: vehicle CRUD list/form.
- Drivers: list + form.
- Deliveries: list/detail/form with real status updates.
- Live tracking map with telemetry simulation.
- Maintenance: work order list with real create, HTML fixed.
- Warehouse: list + inventory view with real APIs.
- Customers: list + search/pagination.
- Dashboard: KPI cards + Canvas line chart (trends) + Canvas doughnut (fleet).
- Reports: report catalog + real ChartService line + doughnut charts bound to live API data.
- Admin: settings, user management, notifications center.
- NotificationService for app-wide alerts.
- Search bar quick navigation in layout shell.

## Features still to add
- Real GPS device ingestion (HTTP/MQTT) beyond dev simulation.
- Settings persistence to backend (currently localStorage only).
- Expanded test coverage (xUnit + Vitest).
- Multi-org onboarding flow.
- Audit log viewer UI.
- Export (PDF/Excel) for reports.
- Mobile-responsive map view.

## Running
See **README.md** — it is kept current. Short version:

```bash
docker compose up -d postgres
./scripts/start-backend.sh          # or .\scripts\start-backend.ps1
./scripts/start-frontend.sh         # ng serve + proxy.conf.json (required for /api)
```

`dotnet ef database update` is not needed for day-to-day work: migrations apply at startup.
Default dev credentials are Development-only (`admin@atlas.com` / `Admin123!`); outside
Development seeding requires `Seed__AdminPassword` and refuses to guess one.
