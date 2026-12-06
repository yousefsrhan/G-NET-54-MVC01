using Microsoft.EntityFrameworkCore;

namespace PowerGym.DataAccess.Data;

public static class PowerGymDbContextFactory
{
    private const string DefaultConnectionString =
        "Server=.; Database=PowerGymDb; Trusted_Connection=true; TrustServerCertificate=true";

    private static string _connectionString = DefaultConnectionString;

    public static void Initialize(string connectionString)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new ArgumentException("Connection string cannot be empty.", nameof(connectionString));
        }

        _connectionString = connectionString;
    }

    public static PowerGymDbContext Create()
    {
        var options = new DbContextOptionsBuilder<PowerGymDbContext>()
            .UseSqlServer(_connectionString)
            .Options;

        return new PowerGymDbContext(options);
    }
}
