using Microsoft.EntityFrameworkCore;
using PowerGym.DataAccess.Data;
using PowerGym.DataAccess.Entities;

namespace PowerGym.DataAccess.Repositories;

public class SessionRepository(PowerGymDbContext db) : ISessionRepository
{
    public async Task<IEnumerable<Session>> GetAll()
        => await db.Sessions.ToListAsync();

    public async Task<Session?> GetSessionById(int id)
        => await db.Sessions.FirstOrDefaultAsync(s => s.Id == id);

    public void Add(Session session)
        => db.Sessions.Add(session);

    public void Update(Session session)
        => db.Sessions.Update(session);

    public void Delete(Session session)
    {
        if (db.MemberSessions.Any(ms => ms.SessionId == session.Id))
        {
            throw new InvalidOperationException(
                "Cannot delete a session that still has bookings.");
        }

        db.Sessions.Remove(session);
    }

    public async Task<int> SaveChanges()
        => await db.SaveChangesAsync();
}