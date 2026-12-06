using Microsoft.AspNetCore.Mvc;
using PowerGym.DataAccess.Data;
using PowerGym.DataAccess.Repositories;

namespace PowerGym.Presentation.Controllers;

public class PlansController : Controller
{
    public async Task<IActionResult> Index()
    {
        using var context = PowerGymDbContextFactory.Create();
        IPlanRepository repository = new PlanRepository(context);

        var plans = await repository.GetAllAsync();
        return View(plans);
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

        return View(plan);
    }
}
