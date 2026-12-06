using PowerGym.DataAccess.Data;

namespace PowerGym.DataAccess.Data.Seed;

public class DatabaseSeeder
{
    public static async Task SeedAsync(PowerGymDbContext context)
    {
        await CategorySeeder.SeedAsync(context);
        await PlanSeeder.SeedAsync(context);
        await TrainerSeeder.SeedAsync(context);
        await MemberSeeder.SeedAsync(context);
        await MembershipSeeder.SeedAsync(context);
    }
}
