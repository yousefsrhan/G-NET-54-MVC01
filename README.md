# PowerGym

ASP.NET Core MVC gym management application. This branch contains the Phase 1
foundation plus the read-only Plans screens.

## Architecture

Three tiers, referenced in one direction only:

```
PowerGym.Presentation  ->  PowerGym.Business  ->  PowerGym.Data (PowerGym.DataAccess.csproj)
```

| Project | Purpose |
|---|---|
| `PowerGym.Presentation` | MVC controllers, Razor views and static assets |
| `PowerGym.Business` | Business layer (implemented in later phases) |
| `PowerGym.Data` | EF Core entities, configurations, `DbContext`, seeders and migrations |

`PowerGym.Presentation` has **no direct project reference to `PowerGym.Data`**.
In this phase it still uses `PowerGymDbContext` and the entity types, which .NET
makes visible transitively through `PowerGym.Business`. Once the business layer
grows services and abstractions, those DataAccess types will move behind it.

## Requirements

- .NET 10 SDK
- SQL Server (local default instance)
- `dotnet-ef` as a local tool (already pinned in `.config/dotnet-tools.json`)

## Configuration

The connection string lives in `PowerGym.Presentation/appsettings.json`:

```json
"ConnectionStrings": {
  "Default": "Server=.; Database=PowerGymDb; Trusted_Connection=true; TrustServerCertificate=true"
}
```

`Program.cs` registers the context with `AddDbContext` and injects it into
controllers. There is no custom context factory and no extra IoC setup.

> `Microsoft.EntityFrameworkCore.Design` in the Presentation project is tooling
> only. It lets `dotnet ef` use the web project as the startup project and is not
> an application dependency.

## First run

```powershell
dotnet tool restore
dotnet ef database update --project PowerGym.Data/PowerGym.DataAccess.csproj --startup-project PowerGym.Presentation/PowerGym.Presentation.csproj
dotnet run --project PowerGym.Presentation
```

The database is seeded automatically at startup. Seeding is idempotent and
creates categories, plans, trainers, members, health records and memberships.

## Database reset

The database only contains demo data. To rebuild it from the current model:

```powershell
dotnet ef database drop --force --project PowerGym.Data/PowerGym.DataAccess.csproj --startup-project PowerGym.Presentation/PowerGym.Presentation.csproj
dotnet ef database update --project PowerGym.Data/PowerGym.DataAccess.csproj --startup-project PowerGym.Presentation/PowerGym.Presentation.csproj
dotnet run --project PowerGym.Presentation
```

The single migration is `20261206044131_InitialCreate`.

## What works

- `/` — home page
- `/Plans` — list of plans
- `/Plans/Details/{id}` — plan details, including `CreatedAt` / `UpdatedAt`

Audit timestamps come from `BaseEntity` (`Id`, `CreatedAt`, `UpdatedAt`) and are
stamped by the context on save. The live database schema already uses
`UpdatedAt`, so keep that name.

## Not implemented yet

- `IPlanRepository` is an empty placeholder for you to implement.
- The Edit plan screen and the Activate/Deactivate action are not implemented.
- Logout is a placeholder (`AccountController` does not exist).
- Members, trainers, sessions, memberships and bookings have no UI yet.

Clicking the Edit, Activate/Deactivate or Logout buttons will not find an action,
so those requests return an error status. The read-only pages above load
normally.
