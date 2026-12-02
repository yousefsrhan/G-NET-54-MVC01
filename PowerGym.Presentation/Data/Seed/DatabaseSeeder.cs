namespace PowerGym.Presentation.Data.Seed;

public class DatabaseSeeder
{
    public static async Task SeedAsync(PowerGymDbContext context)
    {
        await PlanSeeder.SeedAsync(context);

    }
}
