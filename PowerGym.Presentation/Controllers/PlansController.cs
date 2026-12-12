using Microsoft.AspNetCore.Mvc;
using PowerGym.Business.Services.Plans;
using PowerGym.Business.ViewModels.Plans;

namespace PowerGym.Presentation.Controllers;

public class PlansController(IPlanService planService) : Controller
{
    private readonly IPlanService _planService = planService;

    public async Task<IActionResult> Index()
    {
        var plans = await _planService.GetAllAsync();
        return View(plans);
    }

    public async Task<IActionResult> Details(int id)
    {
        var plan = await _planService.GetDetailsAsync(id);
        if (plan is null)
        {
            return NotFound();
        }
        return View(plan);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var plan = await _planService.GetForEditAsync(id);
        if (plan is null)
        {
            return NotFound();
        }
        return View(plan);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(EditPlanViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            ModelState.AddModelError("", "Please correct the errors and try again.");
            return View(vm);
        }

        var (succeeded, error) = await _planService.UpdateAsync(vm);
        if (!succeeded)
        {
            ModelState.AddModelError("", error ?? "Could not update the plan.");
            return View(vm);
        }

        TempData["SuccessMessage"] = "Plan updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Activate(int id)
    {
        var (succeeded, error, isActive) = await _planService.ActivateAsync(id);
        if (succeeded)
        {
            TempData["SuccessMessage"] = isActive ? "Plan activated." : "Plan deactivated.";
        }
        else
        {
            TempData["ErrorMessage"] = error ?? "Could not update the plan.";
        }
        return RedirectToAction(nameof(Index));
    }
}
