using Microsoft.EntityFrameworkCore;
using PowerGym.DataAccess.Data;
using PowerGym.DataAccess.Entities;

namespace PowerGym.DataAccess.Data.Seed;

public static class CategorySeeder
{
    public static async Task SeedAsync(PowerGymDbContext context)
    {
        if (await context.Categories.IgnoreQueryFilters().AnyAsync()) return;

        var categories = new List<Category>
        {
            new() { Name = "GeneralFitness" },
            new() { Name = "Yoga" },
            new() { Name = "Boxing" },
            new() { Name = "CrossFit" }
        };

        await context.Categories.AddRangeAsync(categories);
        await context.SaveChangesAsync();
    }
}