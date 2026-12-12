using PowerGym.Business.ViewModels.Trainers;

namespace PowerGym.Business.Services.Trainers;

public interface ITrainerService
{
    Task<IEnumerable<TrainerIndexViewModel>> GetAllAsync();
    Task<TrainerDetailsViewModel?> GetDetailsAsync(int id);
    Task<EditTrainerViewModel?> GetForEditAsync(int id);
    Task<(bool Succeeded, string? Error)> CreateAsync(CreateTrainerViewModel vm);
    Task<(bool Succeeded, string? Error)> UpdateAsync(EditTrainerViewModel vm);
    Task<(bool Succeeded, string? Error)> DeleteAsync(int id);
}
