using Microsoft.EntityFrameworkCore;
using PowerGym.DataAccess.Data;
using PowerGym.DataAccess.Entities;

namespace PowerGym.DataAccess.Repositories;

public class MemberSessionRepository(PowerGymDbContext db) : IMemberSessionRepository
{
    public async Task<IEnumerable<MemberSession>> GetAll()
        => await db.MemberSessions.ToListAsync();

    public async Task<MemberSession?> GetMemberSessionById(int id)
        => await db.MemberSessions.FirstOrDefaultAsync(ms => ms.Id == id);

    public void Add(MemberSession memberSession)
        => db.MemberSessions.Add(memberSession);

    public void Update(MemberSession memberSession)
        => db.MemberSessions.Update(memberSession);

    public void Delete(MemberSession memberSession)
        => db.MemberSessions.Remove(memberSession);

    public async Task<int> SaveChanges()
        => await db.SaveChangesAsync();
}