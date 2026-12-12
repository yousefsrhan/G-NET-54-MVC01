using PowerGym.DataAccess.Data;
using PowerGym.DataAccess.Entities;

namespace PowerGym.DataAccess.Repositories;

public class PlanRepository(PowerGymDbContext db)
    : GenericRepository<Plan>(db), IPlanRepository
{
    public override void Delete(Plan plan)
    {
        if (_db.Memberships.Any(m => m.PlanId == plan.Id))
            throw new InvalidOperationException("Cannot delete a plan that still has memberships.");

        base.Delete(plan);
    }
}
