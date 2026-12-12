using Microsoft.EntityFrameworkCore;
using PowerGym.Business.Services.Plans;
using PowerGym.Business.ViewModels.Plans;
using PowerGym.DataAccess.Data;
using PowerGym.DataAccess.Entities;
using PowerGym.DataAccess.Repositories;
using PowerGym.Tests.TestSupport;

namespace PowerGym.Tests.Services;

public class PlanServiceTests
{
    private static Plan NewPlan(string name, string description, int durationDays, decimal price, bool isActive = true) => new()
    {
        Name = name,
        Description = description,
        DurationDays = durationDays,
        Price = price,
        IsActive = isActive
    };

    [Fact]
    public async Task GetAll_MapsNonDeletedPlansOnly()
    {
        // Arrange
        var context = InMemoryDbFactory.Create();
        context.Plans.AddRange(
            NewPlan("Gold", "Gold plan", 30, 100m, true),
            NewPlan("Silver", "Silver plan", 30, 50m, false)
        );
        await context.SaveChangesAsync();
        context.ChangeTracker.Clear();

        var service = new PlanService(new PlanRepository(context));

        // Act
        var all = await service.GetAllAsync();

        // Assert
        var plans = all.ToList();
        Assert.Equal(2, plans.Count);
        Assert.Contains(plans, p => p.Name == "Gold");
        Assert.Contains(plans, p => p.Name == "Silver");
    }

    [Fact]
    public async Task GetAll_HidesSoftDeletedPlans()
    {
        // Arrange
        var context = InMemoryDbFactory.Create();
        var active = NewPlan("Gold", "Gold plan", 30, 100m, true);
        var toDelete = NewPlan("Retired", "Retired plan", 30, 50m, false);
        context.Plans.AddRange(active, toDelete);
        await context.SaveChangesAsync();
        var toDeleteId = toDelete.Id;
        context.ChangeTracker.Clear();

        var planToDelete = await context.Plans.IgnoreQueryFilters().FirstAsync(p => p.Id == toDeleteId);
        context.Plans.Remove(planToDelete);
        await context.SaveChangesAsync();
        context.ChangeTracker.Clear();

        var service = new PlanService(new PlanRepository(context));

        // Act
        var all = await service.GetAllAsync();

        // Assert
        Assert.Single(all);
        Assert.Equal("Gold", all.Single().Name);
    }

    [Fact]
    public async Task GetDetails_ReturnsNullForMissingId()
    {
        // Arrange
        var context = InMemoryDbFactory.Create();
        var service = new PlanService(new PlanRepository(context));

        // Act
        var result = await service.GetDetailsAsync(999);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetDetails_MapsCreatedAtAndUpdatedAt()
    {
        // Arrange
        var now = DateTime.Now;
        var context = InMemoryDbFactory.Create();
        var plan = NewPlan("Gold", "Gold plan", 30, 100m, true);
        context.Plans.Add(plan);
        await context.SaveChangesAsync();

        // Stamp UpdatedAt through a real update (DbContext ApplyAuditInfo sets UpdatedAt on Modified).
        var serviceForUpdate = new PlanService(new PlanRepository(context));
        var (updated, _) = await serviceForUpdate.UpdateAsync(new EditPlanViewModel
        {
            Id = plan.Id,
            Name = "Gold Updated",
            Description = "Gold plan updated",
            DurationDays = 45,
            Price = 120m
        });
        Assert.True(updated);

        var planId = plan.Id;
        context.ChangeTracker.Clear();

        var service = new PlanService(new PlanRepository(context));

        // Act
        var details = await service.GetDetailsAsync(planId);

        // Assert
        Assert.NotNull(details);
        Assert.Equal(planId, details.Id);
        Assert.Equal("Gold Updated", details.Name);
        Assert.NotEqual(default(DateTime), details.CreatedAt);
        Assert.True(details.CreatedAt >= now.AddMinutes(-1));
        Assert.NotNull(details.UpdatedAt);
        Assert.True(details.UpdatedAt >= details.CreatedAt);
    }

    [Fact]
    public async Task GetForEdit_MapsEditableFieldsAndExcludesIsActive()
    {
        // Arrange
        var context = InMemoryDbFactory.Create();
        var plan = NewPlan("Gold", "Gold plan", 30, 100m, true);
        context.Plans.Add(plan);
        await context.SaveChangesAsync();
        var planId = plan.Id;
        context.ChangeTracker.Clear();

        var service = new PlanService(new PlanRepository(context));

        // Act
        var edit = await service.GetForEditAsync(planId);

        // Assert
        Assert.NotNull(edit);
        Assert.Equal(planId, edit.Id);
        Assert.Equal("Gold", edit.Name);
        Assert.Equal("Gold plan", edit.Description);
        Assert.Equal(30, edit.DurationDays);
        Assert.Equal(100m, edit.Price);
    }

    [Fact]
    public async Task GetForEdit_ReturnsNullForMissingId()
    {
        // Arrange
        var context = InMemoryDbFactory.Create();
        var service = new PlanService(new PlanRepository(context));

        // Act
        var result = await service.GetForEditAsync(999);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task Update_PersistsChangesAndDoesNotTouchIsActive()
    {
        // Arrange
        var context = InMemoryDbFactory.Create();
        var plan = NewPlan("Gold", "Gold plan", 30, 100m, true);
        context.Plans.Add(plan);
        await context.SaveChangesAsync();
        var planId = plan.Id;
        context.ChangeTracker.Clear();

        var service = new PlanService(new PlanRepository(context));

        // Act
        var (succeeded, error) = await service.UpdateAsync(new EditPlanViewModel
        {
            Id = planId,
            Name = "Gold Plus",
            Description = "Gold plan plus",
            DurationDays = 60,
            Price = 150m
        });

        // Assert
        Assert.True(succeeded);
        Assert.Null(error);

        context.ChangeTracker.Clear();
        var updated = await context.Plans.IgnoreQueryFilters().FirstAsync(p => p.Id == planId);
        Assert.Equal("Gold Plus", updated.Name);
        Assert.Equal("Gold plan plus", updated.Description);
        Assert.Equal(60, updated.DurationDays);
        Assert.Equal(150m, updated.Price);
        Assert.True(updated.IsActive); // untouched by update
        Assert.False(updated.IsDeleted);
    }

    [Fact]
    public async Task Update_RejectsDurationDaysOutsideRange()
    {
        // Arrange
        var context = InMemoryDbFactory.Create();
        var plan = NewPlan("Gold", "Gold plan", 30, 100m, true);
        context.Plans.Add(plan);
        await context.SaveChangesAsync();
        var planId = plan.Id;
        context.ChangeTracker.Clear();

        var service = new PlanService(new PlanRepository(context));

        // Act
        var (succeeded, error) = await service.UpdateAsync(new EditPlanViewModel
        {
            Id = planId,
            Name = "Gold",
            Description = "Gold plan",
            DurationDays = 400,
            Price = 100m
        });

        // Assert
        Assert.False(succeeded);
        Assert.NotNull(error);

        context.ChangeTracker.Clear();
        var unchanged = await context.Plans.IgnoreQueryFilters().FirstAsync(p => p.Id == planId);
        Assert.Equal(30, unchanged.DurationDays);
    }

    [Fact]
    public async Task Update_RejectsNegativePrice()
    {
        // Arrange
        var context = InMemoryDbFactory.Create();
        var plan = NewPlan("Gold", "Gold plan", 30, 100m, true);
        context.Plans.Add(plan);
        await context.SaveChangesAsync();
        var planId = plan.Id;
        context.ChangeTracker.Clear();

        var service = new PlanService(new PlanRepository(context));

        // Act
        var (succeeded, error) = await service.UpdateAsync(new EditPlanViewModel
        {
            Id = planId,
            Name = "Gold",
            Description = "Gold plan",
            DurationDays = 30,
            Price = -5m
        });

        // Assert
        Assert.False(succeeded);
        Assert.NotNull(error);

        context.ChangeTracker.Clear();
        var unchanged = await context.Plans.IgnoreQueryFilters().FirstAsync(p => p.Id == planId);
        Assert.Equal(100m, unchanged.Price);
    }

    [Fact]
    public async Task Update_MissingId_Fails()
    {
        // Arrange
        var context = InMemoryDbFactory.Create();
        var service = new PlanService(new PlanRepository(context));

        // Act
        var (succeeded, error) = await service.UpdateAsync(new EditPlanViewModel
        {
            Id = 999,
            Name = "Gold",
            Description = "Gold plan",
            DurationDays = 30,
            Price = 100m
        });

        // Assert
        Assert.False(succeeded);
        Assert.NotNull(error);
    }

    [Fact]
    public async Task Activate_TogglesFalseToTrueAndReturnsState()
    {
        // Arrange
        var context = InMemoryDbFactory.Create();
        var plan = NewPlan("Gold", "Gold plan", 30, 100m, false);
        context.Plans.Add(plan);
        await context.SaveChangesAsync();
        var planId = plan.Id;
        context.ChangeTracker.Clear();

        var service = new PlanService(new PlanRepository(context));

        // Act
        var (succeeded, error, isActive) = await service.ActivateAsync(planId);

        // Assert
        Assert.True(succeeded);
        Assert.Null(error);
        Assert.True(isActive);

        context.ChangeTracker.Clear();
        var toggled = await context.Plans.IgnoreQueryFilters().FirstAsync(p => p.Id == planId);
        Assert.True(toggled.IsActive);
        Assert.False(toggled.IsDeleted);
    }

    [Fact]
    public async Task Activate_TogglesTrueToFalseAndReturnsState()
    {
        // Arrange
        var context = InMemoryDbFactory.Create();
        var plan = NewPlan("Gold", "Gold plan", 30, 100m, true);
        context.Plans.Add(plan);
        await context.SaveChangesAsync();
        var planId = plan.Id;
        context.ChangeTracker.Clear();

        var service = new PlanService(new PlanRepository(context));

        // Act - first toggle: true -> false
        var (succeeded, _, firstState) = await service.ActivateAsync(planId);
        context.ChangeTracker.Clear();
        // Act - second toggle: false -> true
        var (succeeded2, _, secondState) = await service.ActivateAsync(planId);

        // Assert
        Assert.True(succeeded);
        Assert.False(firstState);
        Assert.True(succeeded2);
        Assert.True(secondState);

        context.ChangeTracker.Clear();
        var toggled = await context.Plans.IgnoreQueryFilters().FirstAsync(p => p.Id == planId);
        Assert.True(toggled.IsActive);
        Assert.False(toggled.IsDeleted);
    }

    [Fact]
    public async Task Activate_MissingId_Fails()
    {
        // Arrange
        var context = InMemoryDbFactory.Create();
        var service = new PlanService(new PlanRepository(context));

        // Act
        var (succeeded, error, isActive) = await service.ActivateAsync(999);

        // Assert
        Assert.False(succeeded);
        Assert.NotNull(error);
        Assert.False(isActive);
    }
}
