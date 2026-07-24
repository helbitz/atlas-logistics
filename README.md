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
| Database | PostgreSQL 17 |
| Cache/Queue | Redis 7 |
| Real-time | SignalR (WebSocket) |
| Auth | JWT Bearer + ASP.NET Identity |
| Containerization | Docker + Docker Compose |

## Quick Start

### Prerequisites
- .NET 9 SDK
- Node.js 20+ / npm
- Docker & Docker Compose
- PostgreSQL 17 (or use Docker)

### 1. Start Infrastructure

```bash
docker compose up -d postgres redis
```

### 2. Run Backend

```bash
cd backend
dotnet restore
dotnet ef database update --project src/Infrastructure --startup-project src/API
dotnet run --project src/API
# API runs on http://localhost:8080
```

### 3. Run Frontend

```bash
cd frontend
npm install
ng serve --port 4200
# App runs on http://localhost:4200
```

### Default Credentials

| Email | Password | Role |
|-------|----------|------|
| admin@atlas.com | Admin123! | PlatformOwner |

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
