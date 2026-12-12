using Microsoft.EntityFrameworkCore;
using PowerGym.DataAccess.Data;
using PowerGym.DataAccess.Entities;

namespace PowerGym.DataAccess.Data.Seed;

public static class PlanSeeder
{
    public static async Task SeedAsync(PowerGymDbContext context)
    {
        if (await context.Plans.IgnoreQueryFilters().AnyAsync()) return;

        var plans = new List<Plan>
        {
            new()
            {
                Name = "Basic",
                Description = "Gym floor access during staffed hours",
                DurationDays = 30,
                Price = 300m,
                IsActive = true
            },
            new()
            {
                Name = "Standard",
                Description = "Full gym access + 4 group classes per month",
                DurationDays = 30,
                Price = 550m,
                IsActive = true
            },
            new()
            {
                Name = "Premium",
                Description = "Unlimited gym & group classes + sauna access",
                DurationDays = 90,
                Price = 1400m,
                IsActive = true
            },
            new()
            {
                Name = "Annual VIP",
                Description = "All-inclusive 1-year VIP membership + personal assessment",
                DurationDays = 365,
                Price = 4500m,
                IsActive = true
            },
            new()
            {
                Name = "Winter Promo (Retired)",
                Description = "Old seasonal offer - soft deleted",
                DurationDays = 60,
                Price = 700m,
                IsActive = false
            }
        };

        await context.Plans.AddRangeAsync(plans);
        await context.SaveChangesAsync();
    }
}