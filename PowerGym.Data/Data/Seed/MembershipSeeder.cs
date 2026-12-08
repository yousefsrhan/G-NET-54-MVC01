using Microsoft.EntityFrameworkCore;
using PowerGym.DataAccess.Data;
using PowerGym.DataAccess.Entities;

namespace PowerGym.DataAccess.Data.Seed;

public static class MembershipSeeder
{
    public static async Task SeedAsync(PowerGymDbContext context)
    {
        if (await context.Memberships.IgnoreQueryFilters().AnyAsync()) return;

        var members = await context.Members.IgnoreQueryFilters().OrderBy(m => m.Id).ToListAsync();
        var basicPlan = await context.Plans.IgnoreQueryFilters().FirstAsync(p => p.Name == "Basic");
        var premiumPlan = await context.Plans.IgnoreQueryFilters().FirstAsync(p => p.Name == "Premium");
        var annualPlan = await context.Plans.IgnoreQueryFilters().FirstAsync(p => p.Name == "Annual VIP");

        var now = DateTime.Now;

        var memberships = new List<Membership>
        {
            new()
            {
                MemberId = members[0].Id,
                PlanId = annualPlan.Id,
                StartDate = now.AddDays(-15),
                EndDate = now.AddDays(-15 + annualPlan.DurationDays)
            },
            new()
            {
                MemberId = members[1].Id,
                PlanId = premiumPlan.Id,
                StartDate = now.AddDays(-5),
                EndDate = now.AddDays(-5 + premiumPlan.DurationDays)
            },
            new()
            {
                MemberId = members[2].Id,
                PlanId = basicPlan.Id,
                StartDate = now.AddDays(-40),
                EndDate = now.AddDays(-40 + basicPlan.DurationDays)
            }
        };

        await context.Memberships.AddRangeAsync(memberships);
        await context.SaveChangesAsync();
    }
}