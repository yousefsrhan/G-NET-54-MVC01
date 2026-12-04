using Microsoft.EntityFrameworkCore;
using PowerGym.DataAccess.Data;
using PowerGym.DataAccess.Entities;

namespace PowerGym.DataAccess.Data.Seed;

public static class CategorySeeder
{
    public static async Task SeedAsync(PowerGymDbContext context)
    {
        if (await context.Categories.AnyAsync()) return;

        var categories = new List<Category>
        {
            new() { CategoryName = "GeneralFitness" },
            new() { CategoryName = "Yoga" },
            new() { CategoryName = "Boxing" },
            new() { CategoryName = "CrossFit" }
        };

        await context.Categories.AddRangeAsync(categories);
        await context.SaveChangesAsync();
    }
}