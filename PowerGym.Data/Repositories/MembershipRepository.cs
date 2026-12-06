using Microsoft.EntityFrameworkCore;
using PowerGym.DataAccess.Data;
using PowerGym.DataAccess.Entities;

namespace PowerGym.DataAccess.Repositories;

public class MembershipRepository(PowerGymDbContext db) : IMembershipRepository
{
    public async Task<IEnumerable<Membership>> GetAll()
        => await db.Memberships.ToListAsync();

    public async Task<Membership?> GetMembershipById(int id)
        => await db.Memberships.FirstOrDefaultAsync(m => m.Id == id);

    public void Add(Membership membership)
        => db.Memberships.Add(membership);

    public void Update(Membership membership)
        => db.Memberships.Update(membership);

    public void Delete(Membership membership)
        => db.Memberships.Remove(membership);

    public async Task<int> SaveChanges()
        => await db.SaveChangesAsync();
}