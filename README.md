# Reactivities

Reactivities is a layered .NET API with a React TypeScript client.

## Project Structure

- `API`: ASP.NET Core startup project and HTTP endpoints
- `Application`: application services and use cases
- `Domain`: domain entities
- `Persistence`: Entity Framework Core data access
- `client`: React TypeScript frontend built with Vite

## Requirements

- .NET SDK 10
- Node.js 20 or newer
- npm

## Install Backend

From the repository root:

```bash
dotnet restore Reactivities.slnx
```

## Run Backend

```bash
dotnet run --project API/API.csproj
```

The API includes activity endpoints:

```text
GET /api/activities
GET /api/activities/{id}
```

## Backend Database

The API is configured for SQLite through `API/appsettings.Development.json` during local development:

```json
"ConnectionStrings": {
  "DefaultConnection": "Data source=reactivities.db"
}
```

Entity Framework Core is configured with `Persistence/AppDbContext.cs` and registered in `API/Program.cs`.

On API startup, pending migrations are applied and seed activities are inserted when the database is empty.

## Install Frontend

```bash
cd client
npm install
```

## Run Frontend

```bash
npm run dev
```

## Build

Backend:

```bash
dotnet build Reactivities.slnx
```

Frontend:

```bash
cd client
npm run build
```
