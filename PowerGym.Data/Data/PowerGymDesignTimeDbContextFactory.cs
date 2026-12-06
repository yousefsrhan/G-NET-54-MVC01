using Microsoft.EntityFrameworkCore.Design;

namespace PowerGym.DataAccess.Data;

/// <summary>
/// Allows the EF Core tooling (migrations) to create the context without
/// running the ASP.NET Core host.
/// </summary>
public sealed class PowerGymDesignTimeDbContextFactory : IDesignTimeDbContextFactory<PowerGymDbContext>
{
    public PowerGymDbContext CreateDbContext(string[] args) => PowerGymDbContextFactory.Create();
}
