using Microsoft.EntityFrameworkCore;
using PowerGym.DataAccess.Data;
using PowerGym.DataAccess.Entities;

namespace PowerGym.DataAccess.Repositories;

public class PlanRepository(PowerGymDbContext context) : IPlanRepository
{
    public async Task<IReadOnlyList<Plan>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await context.Plans
            .AsNoTracking()
            .OrderBy(p => p.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<Plan?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await context.Plans
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }

    public async Task<bool> HasActiveMembershipsAsync(int planId, CancellationToken cancellationToken = default)
    {
        var today = DateTime.Now;

        return await context.Memberships
            .AnyAsync(
                membership => membership.PlanId == planId
                              && membership.StartDate <= today
                              && membership.EndDate >= today,
                cancellationToken);
    }

    public void Update(Plan plan)
    {
        context.Plans.Update(plan);
    }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return context.SaveChangesAsync(cancellationToken);
    }
}
