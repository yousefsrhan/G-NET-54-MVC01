using Microsoft.EntityFrameworkCore;
using PowerGym.DataAccess.Data;
using PowerGym.DataAccess.Entities;

namespace PowerGym.DataAccess.Repositories;

public class HealthRecordRepository(PowerGymDbContext db) : IHealthRecordRepository
{
    public async Task<IEnumerable<HealthRecord>> GetAll()
        => await db.HealthRecords.ToListAsync();

    public async Task<HealthRecord?> GetHealthRecordById(int id)
        => await db.HealthRecords.FirstOrDefaultAsync(hr => hr.Id == id);

    public void Add(HealthRecord healthRecord)
        => db.HealthRecords.Add(healthRecord);

    public void Update(HealthRecord healthRecord)
        => db.HealthRecords.Update(healthRecord);

    public void Delete(HealthRecord healthRecord)
        => db.HealthRecords.Remove(healthRecord);

    public async Task<int> SaveChanges()
        => await db.SaveChangesAsync();
}