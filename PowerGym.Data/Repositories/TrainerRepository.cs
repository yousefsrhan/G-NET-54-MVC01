using PowerGym.DataAccess.Data;
using PowerGym.DataAccess.Entities;

namespace PowerGym.DataAccess.Repositories;

public class TrainerRepository(PowerGymDbContext db)
    : GenericRepository<Trainer>(db), ITrainerRepository
{
    public override void Delete(Trainer trainer)
    {
        if (_db.Sessions.Any(s => s.TrainerId == trainer.Id))
            throw new InvalidOperationException("Cannot delete a trainer that still has sessions.");

        base.Delete(trainer);
    }
}
