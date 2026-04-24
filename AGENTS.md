# AGENTS.md

## Project Overview

Reactivities is a layered .NET API with a React TypeScript frontend.

The backend uses ASP.NET Core, Entity Framework Core, and SQLite. The frontend uses React, TypeScript, and Vite.

## Project Structure

- `API`: ASP.NET Core startup project, HTTP endpoints, app configuration, service registration
- `Application`: application services, interfaces, and use-case logic
- `Domain`: domain entities and core business models
- `Persistence`: EF Core database context and data access implementation
- `client`: React TypeScript frontend

## Backend Layering

Layer dependencies should flow inward:

- `API` references `Application` and `Persistence`
- `Persistence` references `Application` and `Domain`
- `Application` references `Domain`
- `Domain` should not reference other project layers

Keep HTTP concerns in `API`, business/use-case concerns in `Application`, database concerns in `Persistence`, and entity definitions in `Domain`.

## Current Backend Entry Points

- `API/Program.cs`
- `API/Controllers/BaseApiController.cs`
- `API/Controllers/ActivitiesController.cs`
- `Persistence/AppDbContext.cs`
- `Domain/Activity.cs`

Current API endpoints:

```text
GET /api/activities
GET /api/activities/{id}
```

## Database

SQLite is configured through `API/appsettings.Development.json` for local development.

Connection string:

```json
"DefaultConnection": "Data source=reactivities.db"
```

EF Core packages:

- `Microsoft.EntityFrameworkCore.Sqlite` in `Persistence`
- `Microsoft.EntityFrameworkCore.Design` in `API`

Use EF Core migrations from the repository root when needed:

```bash
dotnet ef migrations add InitialCreate -p Persistence -s API
dotnet ef database update -p Persistence -s API
```

The API startup applies pending migrations and runs `Persistence/DbInitializer.cs` to seed activities when the database is empty.

## Frontend

The React app is in `client`.

Important files:

- `client/src/main.tsx`
- `client/src/App.tsx`
- `client/package.json`
- `client/vite.config.ts`

## Common Commands

Restore backend:

```bash
dotnet restore Reactivities.slnx
```

Build backend:

```bash
dotnet build Reactivities.slnx
```

Run backend:

```bash
dotnet run --project API/API.csproj
```

Install frontend dependencies:

```bash
cd client
npm install
```

Run frontend:

```bash
cd client
npm run dev
```

Build frontend:

```bash
cd client
npm run build
```

## Development Guidelines

- Keep domain entities in `Domain`.
- Keep use-case and application logic in `Application`.
- Keep EF Core and database implementation details in `Persistence`.
- Keep HTTP endpoints and startup configuration in `API`.
- Avoid adding persistence, HTTP, or frontend dependencies to `Domain`.
- Prefer small, focused changes.
- Do not commit generated artifacts such as `bin`, `obj`, `node_modules`, `dist`, or SQLite database files.
- Build both backend and frontend after meaningful changes.

## Verification Checklist

Before handing off work:

- Run `dotnet build Reactivities.slnx`
- Run `npm run build` from `client`
- Confirm generated files are ignored by `.gitignore`
