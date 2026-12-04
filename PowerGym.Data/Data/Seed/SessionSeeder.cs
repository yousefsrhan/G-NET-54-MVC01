using Microsoft.EntityFrameworkCore;
using PowerGym.Presentation.Models;
using PowerGym.Presentation.Models.Enums;

namespace PowerGym.Presentation.Data.Seed;

public static class SessionSeeder
{
    public static async Task SeedAsync(PowerGymDbContext context)
    {
        if (await context.Sessions.AnyAsync()) return;

        var yogaCat = await context.Categories.FirstAsync(c => c.CategoryName == "Yoga");
        var boxingCat = await context.Categories.FirstAsync(c => c.CategoryName == "Boxing");
        var crossFitCat = await context.Categories.FirstAsync(c => c.CategoryName == "CrossFit");

        var yogaTrainer = await context.Trainers.FirstAsync(t => t.Specialty == Specialty.Yoga);
        var boxingTrainer = await context.Trainers.FirstAsync(t => t.Specialty == Specialty.Boxing);
        var crossFitTrainer = await context.Trainers.FirstAsync(t => t.Specialty == Specialty.CrossFit);

        var now = DateTime.Now;

        var sessions = new List<Session>
        {
            new()
            {
                Description = "Morning Mobility & Vinyasa Yoga",
                Capacity = 15,
                StartDate = now.AddDays(-2).AddHours(-2),
                EndDate = now.AddDays(-2),
                CategoryId = yogaCat.Id,
                TrainerId = yogaTrainer.Id
            },
            new()
            {
                Description = "High-Intensity Boxing Fundamentals",
                Capacity = 12,
                StartDate = now.AddMinutes(-30),
                EndDate = now.AddMinutes(60),
                CategoryId = boxingCat.Id,
                TrainerId = boxingTrainer.Id
            },
            new()
            {
                Description = "Evening CrossFit WOD Challenge",
                Capacity = 20,
                StartDate = now.AddDays(1).AddHours(2),
                EndDate = now.AddDays(1).AddHours(3),
                CategoryId = crossFitCat.Id,
                TrainerId = crossFitTrainer.Id
            }
        };

        await context.Sessions.AddRangeAsync(sessions);
        await context.SaveChangesAsync();
    }
}