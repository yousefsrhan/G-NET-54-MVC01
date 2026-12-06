using PowerGym.DataAccess.Entities;

namespace PowerGym.DataAccess.Repositories;

public interface IPlanRepository
{
    Task<IReadOnlyList<Plan>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<Plan?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<bool> HasActiveMembershipsAsync(int planId, CancellationToken cancellationToken = default);

    void Update(Plan plan);

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
