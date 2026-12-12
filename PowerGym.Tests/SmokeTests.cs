using Xunit;
using PowerGym.DataAccess.Data;
using PowerGym.DataAccess.Entities;
using PowerGym.Tests.TestSupport;

namespace PowerGym.Tests;

public class SmokeTests
{
    [Fact]
    public void CanAddPlanAndSaveChanges()
    {
        // Arrange
        var context = InMemoryDbFactory.Create();
        var plan = new Plan
        {
            Name = "Smoke Test Plan",
            Description = "Plan created by smoke test",
            DurationDays = 30,
            Price = 99.99m,
            IsActive = true,
        };

        // Act
        context.Plans.Add(plan);
        context.SaveChanges();

        // Assert
        Assert.True(plan.Id > 0);
        Assert.NotEqual(default(DateTime), plan.CreatedAt);
    }
}
