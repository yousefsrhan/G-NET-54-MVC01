using Microsoft.EntityFrameworkCore;
using PowerGym.DataAccess.Data;
using PowerGym.DataAccess.Entities;

namespace PowerGym.DataAccess.Repositories;

public class MemberRepository(PowerGymDbContext db) : IMemberRepository
{
    public async Task<IEnumerable<Member>> GetAll()
        => await db.Members.ToListAsync();

    public async Task<Member?> GetMemberById(int id)
        => await db.Members.FirstOrDefaultAsync(m => m.Id == id);

    public void Add(Member member)
        => db.Members.Add(member);

    public void Update(Member member)
        => db.Members.Update(member);

    public void Delete(Member member)
    {
        if (db.Memberships.Any(m => m.MemberId == member.Id))
        {
            throw new InvalidOperationException(
                "Cannot delete a member that still has memberships.");
        }

        // HealthRecord shares the member's key (1:1), so hide it with the member.
        var healthRecord = db.HealthRecords.FirstOrDefault(hr => hr.Id == member.Id);
        if (healthRecord is not null)
        {
            db.HealthRecords.Remove(healthRecord);
        }

        db.Members.Remove(member);
    }

    public async Task<int> SaveChanges()
        => await db.SaveChangesAsync();
}