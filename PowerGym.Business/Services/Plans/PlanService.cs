using PowerGym.Business.ViewModels.Plans;
using PowerGym.DataAccess.Data;
using PowerGym.DataAccess.Entities;
using PowerGym.DataAccess.Repositories;

namespace PowerGym.Business.Services.Plans;

public class PlanService(IGenericRepository<Plan> repo) : IPlanService
{
    private readonly IGenericRepository<Plan> _repo = repo;

    public async Task<IEnumerable<PlanIndexViewModel>> GetAllAsync()
    {
        var plans = await _repo.GetAll();
        return plans.Select(p => new PlanIndexViewModel
        {
            Id = p.Id,
            Name = p.Name,
            Description = p.Description,
            DurationDays = p.DurationDays,
            Price = p.Price,
            IsActive = p.IsActive
        });
    }

    public async Task<PlanDetailsViewModel?> GetDetailsAsync(int id)
    {
        var plan = await _repo.GetById(id);
        if (plan is null) return null;

        return new PlanDetailsViewModel
        {
            Id = plan.Id,
            Name = plan.Name,
            Description = plan.Description,
            DurationDays = plan.DurationDays,
            Price = plan.Price,
            IsActive = plan.IsActive,
            CreatedAt = plan.CreatedAt,
            UpdatedAt = plan.UpdatedAt
        };
    }

    public async Task<EditPlanViewModel?> GetForEditAsync(int id)
    {
        var plan = await _repo.GetById(id);
        if (plan is null) return null;

        return new EditPlanViewModel
        {
            Id = plan.Id,
            Name = plan.Name,
            Description = plan.Description,
            DurationDays = plan.DurationDays,
            Price = plan.Price
        };
    }

    public async Task<(bool Succeeded, string? Error)> UpdateAsync(EditPlanViewModel vm)
    {
        var plan = await _repo.GetById(vm.Id);
        if (plan is null) return (false, "Plan not found.");

        var name = vm.Name.Trim();
        var description = vm.Description.Trim();

        if (vm.DurationDays < 1 || vm.DurationDays > 365)
            return (false, "Duration days must be between 1 and 365.");
        if (vm.Price < 0)
            return (false, "Price must be zero or greater.");

        plan.Name = name;
        plan.Description = description;
        plan.DurationDays = vm.DurationDays;
        plan.Price = vm.Price;

        _repo.Update(plan);
        await _repo.SaveChanges();

        return (true, null);
    }

    public async Task<(bool Succeeded, string? Error, bool IsActive)> ActivateAsync(int id)
    {
        var plan = await _repo.GetById(id);
        if (plan is null) return (false, "Plan not found.", false);

        plan.IsActive = !plan.IsActive;
        _repo.Update(plan);
        await _repo.SaveChanges();

        return (true, null, plan.IsActive);
    }
}
