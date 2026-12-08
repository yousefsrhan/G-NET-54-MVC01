using Microsoft.EntityFrameworkCore;
using PowerGym.DataAccess.Data;
using PowerGym.DataAccess.Entities;

namespace PowerGym.DataAccess.Data.Seed;

public static class MemberSessionSeeder
{
    public static async Task SeedAsync(PowerGymDbContext context)
    {
        if (await context.MemberSessions.IgnoreQueryFilters().AnyAsync()) return;

        var members = await context.Members.IgnoreQueryFilters().OrderBy(m => m.Id).ToListAsync();
        var sessions = await context.Sessions.IgnoreQueryFilters().OrderBy(s => s.Id).ToListAsync();

        var bookings = new List<MemberSession>
        {
            new()
            {
                MemberId = members[1].Id,
                SessionId = sessions[0].Id,
                BookingDate = DateTime.Now.AddDays(-3),
                IsAttended = true
            },
            new()
            {
                MemberId = members[0].Id,
                SessionId = sessions[1].Id,
                BookingDate = DateTime.Now.AddDays(-1),
                IsAttended = false
            },
            new()
            {
                MemberId = members[0].Id,
                SessionId = sessions[2].Id,
                BookingDate = DateTime.Now,
                IsAttended = false
            }
        };

        await context.MemberSessions.AddRangeAsync(bookings);
        await context.SaveChangesAsync();
    }
}