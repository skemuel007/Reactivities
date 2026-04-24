# Architecture

## Overview

Reactivities is split into a layered .NET backend and a React TypeScript frontend.

The backend owns API behavior, application logic, domain entities, and persistence. The frontend owns browser UI and client-side interactions.

## Backend Architecture

The backend follows a layered structure:

```text
API -> Application -> Domain
API -> Persistence -> Domain
Persistence -> Application
```

### `Domain`

Purpose:

- Defines core business entities.
- Contains models that should be independent of infrastructure concerns.

Current entity:

- `Activity`

Rules:

- Do not reference ASP.NET Core, EF Core, persistence, or frontend code from this layer.
- Keep domain models focused on business state and behavior.

### `Application`

Purpose:

- Coordinates application use cases.
- Defines interfaces needed by application logic.
- Depends on `Domain`.

Current components:

- `Activities/IActivityRepository.cs`
- `Activities/ActivityService.cs`
- `DependencyInjection.cs`

Rules:

- Keep orchestration and use-case logic here.
- Define abstractions here when the application needs infrastructure behavior.
- Do not put EF Core-specific code here.

### `Persistence`

Purpose:

- Implements data access.
- Contains EF Core database context and persistence implementations.
- Depends on `Application` and `Domain`.

Current components:

- `AppDbContext.cs`
- `Activities/InMemoryActivityRepository.cs`
- `DependencyInjection.cs`

Rules:

- Keep database configuration and EF Core code here.
- Implement application abstractions here.
- Keep migrations in this project when migrations are added.

### `API`

Purpose:

- Starts the ASP.NET Core application.
- Registers application and persistence services.
- Defines HTTP endpoints.
- Owns configuration such as connection strings.

Current components:

- `Program.cs`
- `Controllers/BaseApiController.cs`
- `Controllers/ActivitiesController.cs`
- `appsettings.json`
- `appsettings.Development.json`

Rules:

- Keep endpoint mapping and HTTP-specific behavior here.
- Register services through layer-specific dependency injection extension methods.
- Avoid placing domain or data access logic directly in endpoints.

## Database Design

The backend is configured for SQLite through EF Core.

Local development configuration lives in `API/appsettings.Development.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Data source=reactivities.db"
}
```

`AppDbContext` lives in `Persistence` and exposes the `Activities` set.

Migrations should use `Persistence` as the migrations project and `API` as the startup project:

```bash
dotnet ef migrations add InitialCreate -p Persistence -s API
dotnet ef database update -p Persistence -s API
```

`API/Program.cs` applies pending migrations at startup and then calls `Persistence/DbInitializer.cs` to seed activities when the database is empty.

## Frontend Architecture

The frontend is a Vite React TypeScript application in `client`.

Current important files:

- `client/src/main.tsx`: React app entry point
- `client/src/App.tsx`: root app component
- `client/package.json`: scripts and frontend dependencies
- `client/vite.config.ts`: Vite configuration

Recommended frontend organization as the app grows:

```text
client/src/
  app/          shared app setup, providers, routing
  features/     feature-specific UI and behavior
  components/   reusable UI components
  lib/          shared utilities and API client code
  types/        shared TypeScript types
```

Rules:

- Keep feature-specific components close to their feature.
- Keep reusable components generic and free of feature-specific assumptions.
- Keep API request code out of visual components when it becomes non-trivial.
- Use TypeScript types for API responses that cross the frontend/backend boundary.

## Backend And Frontend Contract

Current API contract:

```text
GET /api/activities
GET /api/activities/{id}
```

The endpoint returns activities from the backend. As the app grows, keep response shapes stable and document changes in this file or a dedicated API contract document.

Recommended cross-boundary conventions:

- Use `/api/...` routes for backend endpoints.
- Keep DTOs explicit when API responses differ from domain entities.
- Keep frontend TypeScript types aligned with API response shapes.
- Avoid exposing persistence-specific details in API responses.

## Build And Verification

Backend build:

```bash
dotnet build Reactivities.slnx
```

Frontend build:

```bash
cd client
npm run build
```

Run both before handing off meaningful changes.
