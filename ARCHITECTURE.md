# SmartMenu Architecture Overview

The SmartMenu solution follows the layered MVC + modular architecture defined in the course report (Section V.1). The source tree is organised into bounded contexts that map directly to the domain packages (`auth`, `template`, `menu`, `playlist`, `schedule`, `device`, `report`, `integration`, `logging`, `data`).

## Solution Layout

```
SmartMenu.sln
├── src/
│   ├── SmartMenu.Domain/              # Domain entities, value objects, enums (pure business logic)
│   ├── SmartMenu.Application/         # Application contracts (services, repositories, cross-cutting abstractions)
│   ├── SmartMenu.Infrastructure/      # EF Core persistence, concrete service implementations, notifications
│   ├── SmartMenu.Api/                 # Public REST API host (controllers, swagger, SignalR hubs - TBD)
│   ├── SmartMenu.AdminPortal/         # Razor Pages admin UI consuming application services
│   ├── SmartMenu.SmartTV/             # SmartTV display client (Blazor WebAssembly scaffold)
│   ├── SmartMenu.BackgroundJobs/      # Worker service for backups, data integrity, monitoring jobs
│   └── SmartMenu.Integration/         # Shared integration helpers (service discovery, adapters)
├── tests/                             # Automated test projects (TBD)
└── tasks/                             # Requirement-driven task breakdown
```

## Layering & Dependencies

- **Domain**: Independent project containing entities (e.g., `User`, `MenuTemplate`, `Playlist`) and shared base types (`BaseEntity`, `ValueObject`). No external dependencies.
- **Application**: Defines service contracts and abstractions (`IAuthService`, `IMenuService`, `IRepository`, etc.). Depends only on Domain.
- **Infrastructure**: Implements application contracts using EF Core, caching, integrations, and notification stubs. Depends on Domain and Application.
- **Hosts**: `SmartMenu.Api`, `SmartMenu.AdminPortal`, and `SmartMenu.BackgroundJobs` reference Infrastructure to compose the full runtime. The SmartTV client will call the API via HTTP/SignalR.

Dependency flow is one-directional: `Domain ← Application ← Infrastructure ← Hosts`. The worker and UI hosts share the same dependency injection setup through `SmartMenu.Infrastructure.DependencyInjection`.

## Key Packages → Modules

| Report Package | Implementation Area | Notes |
| -------------- | ------------------- | ----- |
| `auth`         | Domain/Auth, Application.Contracts.Auth, Infrastructure.Services.Auth | Handles user auth & roles |
| `template`     | Domain/Templates, Application.Contracts.Templates, Infrastructure.Services.Templates | Template CRUD & instances |
| `menu`         | Domain/Menus, Application.Contracts.Menus, Infrastructure.Services.Menus | Products, categories, POS link |
| `playlist`     | Domain/Playlists, Application.Contracts.Playlists, Infrastructure.Services.Playlists | Playlist orchestration |
| `schedule`     | Domain/Scheduling, Application.Contracts.Scheduling, Infrastructure.Services.Scheduling | Device scheduling & conflicts |
| `device`       | Domain/Devices, Application.Contracts.Devices, Infrastructure.Services.Devices | Device registry & health |
| `report`       | Domain/Reports, Application.Contracts.Reports, Infrastructure.Services.Reports | Analytics & dashboards |
| `integration.*`| Domain/Integrations, Application.Contracts.Integrations, Infrastructure.Services.Integrations | POS, inventory, payment gateways |
| `logging`      | Domain/Logging, Application.Contracts.Logging, Infrastructure.Services.Logging | Audit + monitoring |
| `data`         | Infrastructure.Persistence + repositories | EF Core DbContext & repositories |

## Dependency Injection

`SmartMenu.Infrastructure.DependencyInjection` registers:
- EF Core `SmartMenuDbContext` using the `SmartMenu` connection string.
- Generic repository + unit-of-work abstractions.
- Placeholder service implementations for every module (stubs to be completed in later tasks).
- Notification service stub for real-time messaging.

Hosts call `AddInfrastructure(configuration)` to compose services. Authentication, SignalR, caching, and background jobs will be configured in subsequent tasks once implementations are provided.

## Configuration

Each host includes an `appsettings.json` that maps the provided SQL Server connection string (`SmartMenu`), aligning with `appsettings.json` at the project root. Further configuration (OAuth providers, caching, message broker, etc.) will be added per task requirements.

## Next Steps

1. Implement the data model and EF Core mappings (Task 02).
2. Flesh out service implementations and controllers/APIs per feature modules (Task 03+).
3. Add authentication, SignalR hubs, background job scheduling, and integration adapters.
4. Build the Admin portal UI and SmartTV client.

This document will evolve as features are implemented to keep architecture guidance in sync with the codebase.
