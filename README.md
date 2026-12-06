# PowerGym

ASP.NET Core MVC gym management application. Phase 1 covers the foundation and the Plans module.

## Solution structure

| Project | Purpose |
|---|---|
| `PowerGym.Presentation` | MVC controllers, Razor views, static assets |
| `PowerGym.Business` | Business layer (starts in later phases) |
| `PowerGym.Data` (`PowerGym.DataAccess.csproj`) | EF Core entities, configurations, context, repositories, seeders, migrations |

## Requirements

- .NET 10 SDK
- SQL Server (local default instance)
- EF Core CLI, restored as a local tool

## Configuration

Connection string `Default` in `PowerGym.Presentation/appsettings.json`:

```json
"Server=.; Database=PowerGymDb; Trusted_Connection=true; TrustServerCertificate=true"
```

## First run

```powershell
dotnet tool restore
dotnet ef database update --project PowerGym.Data/PowerGym.DataAccess.csproj --startup-project PowerGym.Presentation/PowerGym.Presentation.csproj
dotnet run --project PowerGym.Presentation
```

Seeding runs automatically at startup and is idempotent. It creates categories, plans, trainers, members, health records, and memberships.

## Database reset

The database holds demo data only. To rebuild it from the current model:

```powershell
dotnet ef database drop --force --project PowerGym.Data/PowerGym.DataAccess.csproj --startup-project PowerGym.Presentation/PowerGym.Presentation.csproj
dotnet ef database update --project PowerGym.Data/PowerGym.DataAccess.csproj --startup-project PowerGym.Presentation/PowerGym.Presentation.csproj
dotnet run --project PowerGym.Presentation
```

## Phase 1 scope

- Minimal `BaseEntity` (`Id`, `CreatedAt`, `UpdatedAt`) and `IAuditable`; audit timestamps are stamped on save.
- EF Core configurations aligned with the gym specification (lengths, uniqueness, precision, check constraints, indexes).
- Manual `PowerGymDbContextFactory` (no dependency injection yet) plus a design-time factory for migrations.
- Non-generic `IPlanRepository` / `PlanRepository`.
- Plans module: list, details, edit (GET/POST with validation), activate/deactivate.
- Deactivation is blocked while a plan has active memberships; edits remain allowed.
- Clean `InitialCreate` migration and demo seed data.

## Known limitations (later phases)

- No authentication or authorization; the Logout button is hidden until Identity is introduced.
- Members, trainers, sessions, memberships, and bookings modules are not implemented yet.
- No dependency injection container, services layer, unit of work, or generic repositories.
