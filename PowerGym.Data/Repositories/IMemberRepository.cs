using PowerGym.DataAccess.Entities;

namespace PowerGym.DataAccess.Repositories;

public interface IMemberRepository : IGenericRepository<Member>
{
    Task<Member?> GetWithHealthRecord(int id);
    Task<Member?> GetForDetails(int id);
}
