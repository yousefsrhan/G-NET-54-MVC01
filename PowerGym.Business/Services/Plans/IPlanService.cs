using PowerGym.Business.ViewModels.Plans;

namespace PowerGym.Business.Services.Plans;

public interface IPlanService
{
    Task<IEnumerable<PlanIndexViewModel>> GetAllAsync();
    Task<PlanDetailsViewModel?> GetDetailsAsync(int id);
    Task<EditPlanViewModel?> GetForEditAsync(int id);
    Task<(bool Succeeded, string? Error)> UpdateAsync(EditPlanViewModel vm);
    Task<(bool Succeeded, string? Error, bool IsActive)> ActivateAsync(int id);
}
