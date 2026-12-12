using Microsoft.EntityFrameworkCore;
using PowerGym.DataAccess.Data;
using PowerGym.DataAccess.Entities;
using PowerGym.DataAccess.Repositories;
using PowerGym.Tests.TestSupport;

namespace PowerGym.Tests.Repositories;

public class PlanRepositoryTests
{
    [Fact]
    public async Task GetAll_ReturnsAllNonDeletedPlans()
    {
        // Arrange
        var context = InMemoryDbFactory.Create();
        var repo = new PlanRepository(context);
        context.Plans.AddRange(
            new Plan { Name = "Gold", Description = "G", DurationDays = 30, Price = 100m, IsActive = true },
            new Plan { Name = "Silver", Description = "S", DurationDays = 30, Price = 50m, IsActive = true }
        );
        await context.SaveChangesAsync();
        context.ChangeTracker.Clear();

        // Act
        var all = await repo.GetAll();

        // Assert
        Assert.Equal(2, all.Count());
    }

    [Fact]
    public async Task GetById_ReturnsPlanById()
    {
        // Arrange
        var context = InMemoryDbFactory.Create();
        var repo = new PlanRepository(context);
        var plan = new Plan { Name = "Gold", Description = "G", DurationDays = 30, Price = 100m, IsActive = true };
        context.Plans.Add(plan);
        await context.SaveChangesAsync();
        var planId = plan.Id;
        context.ChangeTracker.Clear();

        // Act
        var result = await repo.GetById(planId);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(planId, result.Id);
        Assert.Equal("Gold", result.Name);
    }

    [Fact]
    public async Task Add_PersistsNewPlan()
    {
        // Arrange
        var context = InMemoryDbFactory.Create();
        var repo = new PlanRepository(context);
        var plan = new Plan { Name = "Bronze", Description = "B", DurationDays = 30, Price = 30m, IsActive = true };

        // Act
        repo.Add(plan);
        var saved = await repo.SaveChanges();

        // Assert
        Assert.True(saved > 0);
        context.ChangeTracker.Clear();
        var all = await repo.GetAll();
        Assert.Single(all);
        Assert.Equal("Bronze", all.First().Name);
    }

    [Fact]
    public async Task Update_ChangesPlanName()
    {
        // Arrange
        var context = InMemoryDbFactory.Create();
        var repo = new PlanRepository(context);
        var plan = new Plan { Name = "Gold", Description = "G", DurationDays = 30, Price = 100m, IsActive = true };
        context.Plans.Add(plan);
        await context.SaveChangesAsync();
        var planId = plan.Id;
        context.ChangeTracker.Clear();

        // Act
        var fetched = await repo.GetById(planId);
        Assert.NotNull(fetched);
        fetched.Name = "Gold Plus";
        repo.Update(fetched);
        await repo.SaveChanges();
        context.ChangeTracker.Clear();

        var updated = await repo.GetById(planId);

        // Assert
        Assert.NotNull(updated);
        Assert.Equal(planId, updated.Id);
        Assert.Equal("Gold Plus", updated.Name);
    }

    [Fact]
    public async Task SaveChanges_PersistsChanges()
    {
        // Arrange
        var context = InMemoryDbFactory.Create();
        var repo = new PlanRepository(context);
        var plan = new Plan { Name = "Gold", Description = "G", DurationDays = 30, Price = 100m, IsActive = true };
        repo.Add(plan);

        // Act
        var saved = await repo.SaveChanges();

        // Assert
        Assert.True(saved > 0);
        context.ChangeTracker.Clear();
        var all = await repo.GetAll();
        Assert.Single(all);
        Assert.Equal("Gold", all.First().Name);
    }

    [Fact]
    public async Task Delete_ThrowsWhenMembershipsExist()
    {
        // Arrange
        var context = InMemoryDbFactory.Create();
        var repo = new PlanRepository(context);
        var plan = new Plan { Name = "Gold", Description = "G", DurationDays = 30, Price = 100m, IsActive = true };
        var member = new Member
        {
            Name = "Omar",
            Email = "omar@test.com",
            Phone = "01200000000",
            DateOfBirth = new DateOnly(1985, 3, 3),
            Gender = "Male",
            JoinDate = DateTime.Now,
            Address = new Address { BuildingNumber = 3, Street = "3rd St", City = "Alex" },
            HealthRecord = new HealthRecord { Height = 180, Weight = 80, BloodType = "B+", Notes = null }
        };
        context.Plans.Add(plan);
        context.Members.Add(member);
        await context.SaveChangesAsync();

        context.Memberships.Add(new Membership
        {
            MemberId = member.Id,
            PlanId = plan.Id,
            StartDate = DateTime.Today,
            EndDate = DateTime.Today.AddDays(30)
        });
        await context.SaveChangesAsync();

        var planId = plan.Id;
        context.ChangeTracker.Clear();

        var planToDelete = await repo.GetById(planId);
        Assert.NotNull(planToDelete);

        // Act & Assert
        var ex = Assert.Throws<InvalidOperationException>(() => repo.Delete(planToDelete));
        Assert.Equal("Cannot delete a plan that still has memberships.", ex.Message);
    }

    [Fact]
    public async Task Delete_SoftDeletesPlanAndHidesFromGetAll()
    {
        // Arrange
        var context = InMemoryDbFactory.Create();
        var repo = new PlanRepository(context);
        var plan = new Plan { Name = "Gold", Description = "G", DurationDays = 30, Price = 100m, IsActive = true };
        context.Plans.Add(plan);
        await context.SaveChangesAsync();
        var planId = plan.Id;
        context.ChangeTracker.Clear();

        // Act
        var planToDelete = await repo.GetById(planId);
        Assert.NotNull(planToDelete);
        repo.Delete(planToDelete);
        var saved = await repo.SaveChanges();

        // Assert soft delete applied (centralized in DbContext)
        Assert.True(saved > 0);
        Assert.True(planToDelete.IsDeleted);
        Assert.NotNull(planToDelete.DeletedAt);

        // Assert hidden through normal queries (global filter applies)
        context.ChangeTracker.Clear();
        var all = await repo.GetAll();
        Assert.Empty(all);
        var byId = await repo.GetById(planId);
        Assert.Null(byId);

        // Assert still visible via IgnoreQueryFilters
        var deleted = await context.Plans
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(p => p.Id == planId);
        Assert.NotNull(deleted);
        Assert.True(deleted.IsDeleted);
        Assert.NotNull(deleted.DeletedAt);
    }
}
