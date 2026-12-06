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
        => db.Members.Remove(member);

    public async Task<int> SaveChanges()
        => await db.SaveChangesAsync();
}