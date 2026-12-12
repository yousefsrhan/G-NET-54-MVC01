using Microsoft.EntityFrameworkCore;
using PowerGym.DataAccess.Data;
using PowerGym.DataAccess.Entities;

namespace PowerGym.DataAccess.Repositories;

public class MemberRepository(PowerGymDbContext db)
    : GenericRepository<Member>(db), IMemberRepository
{
    public Task<Member?> GetWithHealthRecord(int id) =>
        _dbSet.Include(m => m.HealthRecord).FirstOrDefaultAsync(m => m.Id == id);

    public Task<Member?> GetForDetails(int id) =>
        _dbSet.Include(m => m.HealthRecord)
               .Include(m => m.Memberships).ThenInclude(ms => ms.Plan)
               .FirstOrDefaultAsync(m => m.Id == id);

    public override void Delete(Member member)
    {
        if (_db.Memberships.Any(m => m.MemberId == member.Id))
            throw new InvalidOperationException("Cannot delete a member that still has memberships.");

        var healthRecord = _db.HealthRecords.FirstOrDefault(hr => hr.Id == member.Id);
        if (healthRecord is not null) _db.HealthRecords.Remove(healthRecord);

        base.Delete(member);
    }
}
