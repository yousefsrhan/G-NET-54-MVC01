using Microsoft.AspNetCore.Mvc;
using PowerGym.DataAccess.Data;
using PowerGym.DataAccess.Entities;
using PowerGym.DataAccess.Repositories;
using PowerGym.Presentation.Models.Plans;

namespace PowerGym.Presentation.Controllers;

public class PlansController : Controller
{
    public async Task<IActionResult> Index()
    {
        using var context = PowerGymDbContextFactory.Create();
        IPlanRepository repository = new PlanRepository(context);

        var plans = await repository.GetAllAsync();
        var model = plans.Select(plan => new PlanListItemViewModel
        {
            Id = plan.Id,
            Name = plan.Name,
            Description = plan.Description,
            DurationDays = plan.DurationDays,
            Price = plan.Price,
            IsActive = plan.IsActive
        }).ToList();

        return View(model);
    }

    public async Task<IActionResult> Details(int id)
    {
        using var context = PowerGymDbContextFactory.Create();
        IPlanRepository repository = new PlanRepository(context);

        var plan = await repository.GetByIdAsync(id);
        if (plan is null)
        {
            return NotFound();
        }

        return View(ToDetailsViewModel(plan));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        using var context = PowerGymDbContextFactory.Create();
        IPlanRepository repository = new PlanRepository(context);

        var plan = await repository.GetByIdAsync(id);
        if (plan is null)
        {
            return NotFound();
        }

        return View(new PlanEditViewModel
        {
            Id = plan.Id,
            Name = plan.Name,
            Description = plan.Description,
            DurationDays = plan.DurationDays,
            Price = plan.Price,
            IsActive = plan.IsActive
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, PlanEditViewModel model)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        using var context = PowerGymDbContextFactory.Create();
        IPlanRepository repository = new PlanRepository(context);

        var plan = await repository.GetByIdAsync(id);
        if (plan is null)
        {
            return NotFound();
        }

        plan.Name = model.Name.Trim();
        plan.Description = model.Description.Trim();
        plan.DurationDays = model.DurationDays;
        plan.Price = model.Price;

        repository.Update(plan);
        await repository.SaveChangesAsync();

        TempData["SuccessMessage"] = "Plan updated successfully.";
        return RedirectToAction(nameof(Details), new { id = plan.Id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Activate(int id)
    {
        using var context = PowerGymDbContextFactory.Create();
        IPlanRepository repository = new PlanRepository(context);

        var plan = await repository.GetByIdAsync(id);
        if (plan is null)
        {
            return NotFound();
        }

        if (plan.IsActive)
        {
            if (await repository.HasActiveMembershipsAsync(plan.Id))
            {
                TempData["ErrorMessage"] =
                    "This plan cannot be deactivated while it has active memberships.";
                return RedirectToAction(nameof(Details), new { id = plan.Id });
            }

            plan.IsActive = false;
            TempData["SuccessMessage"] = "Plan deactivated.";
        }
        else
        {
            plan.IsActive = true;
            TempData["SuccessMessage"] = "Plan activated.";
        }

        repository.Update(plan);
        await repository.SaveChangesAsync();

        return RedirectToAction(nameof(Details), new { id = plan.Id });
    }

    private static PlanDetailsViewModel ToDetailsViewModel(Plan plan) => new()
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
