using Microsoft.EntityFrameworkCore;
using PowerGym.Presentation.Data.Models;

namespace PowerGym.Presentation.Data.Seed;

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