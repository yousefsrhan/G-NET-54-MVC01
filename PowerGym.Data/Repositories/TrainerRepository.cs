using Microsoft.EntityFrameworkCore;
using PowerGym.DataAccess.Data;
using PowerGym.DataAccess.Entities;

namespace PowerGym.DataAccess.Repositories;

public class TrainerRepository(PowerGymDbContext db) : ITrainerRepository
{
    public async Task<IEnumerable<Trainer>> GetAll()
        => await db.Trainers.ToListAsync();

    public async Task<Trainer?> GetTrainerById(int id)
        => await db.Trainers.FirstOrDefaultAsync(t => t.Id == id);

    public void Add(Trainer trainer)
        => db.Trainers.Add(trainer);

    public void Update(Trainer trainer)
        => db.Trainers.Update(trainer);

    public void Delete(Trainer trainer)
    {
        if (db.Sessions.Any(s => s.TrainerId == trainer.Id))
        {
            throw new InvalidOperationException(
                "Cannot delete a trainer that still has sessions.");
        }

        db.Trainers.Remove(trainer);
    }

    public async Task<int> SaveChanges()
        => await db.SaveChangesAsync();
}