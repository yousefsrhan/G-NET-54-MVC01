using Microsoft.EntityFrameworkCore;
using PowerGym.DataAccess.Data;

namespace PowerGym.Tests.TestSupport;

public static class InMemoryDbFactory
{
    public static PowerGymDbContext Create() =>
        new(new DbContextOptionsBuilder<PowerGymDbContext>()
            .UseInMemoryDatabase($"PowerGymTests_{Guid.NewGuid():N}")
            .Options);
}
