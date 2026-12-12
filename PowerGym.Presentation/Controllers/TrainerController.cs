using Microsoft.AspNetCore.Mvc;
using PowerGym.Business.Services.Trainers;
using PowerGym.Business.ViewModels.Trainers;

namespace PowerGym.Presentation.Controllers;

public class TrainerController(ITrainerService trainerService) : Controller
{
    private readonly ITrainerService _trainerService = trainerService;

    public async Task<IActionResult> Index()
    {
        var trainers = await _trainerService.GetAllAsync();
        return View(trainers);
    }

    public async Task<IActionResult> Details(int id)
    {
        var trainer = await _trainerService.GetDetailsAsync(id);
        if (trainer is null)
        {
            return NotFound();
        }
        return View(trainer);
    }

    public IActionResult Create()
    {
        return View(new CreateTrainerViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateTrainerViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            ModelState.AddModelError("", "Please correct the errors and try again.");
            return View(vm);
        }

        var (succeeded, error) = await _trainerService.CreateAsync(vm);
        if (!succeeded)
        {
            ModelState.AddModelError("", error ?? "Could not create the trainer.");
            return View(vm);
        }

        TempData["SuccessMessage"] = "Trainer created successfully.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var trainer = await _trainerService.GetForEditAsync(id);
        if (trainer is null)
        {
            return NotFound();
        }
        return View(trainer);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(EditTrainerViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            ModelState.AddModelError("", "Please correct the errors and try again.");
            return View(vm);
        }

        var (succeeded, error) = await _trainerService.UpdateAsync(vm);
        if (!succeeded)
        {
            ModelState.AddModelError("", error ?? "Could not update the trainer.");
            return View(vm);
        }

        TempData["SuccessMessage"] = "Trainer updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var (succeeded, error) = await _trainerService.DeleteAsync(id);
        if (succeeded)
        {
            TempData["SuccessMessage"] = "Trainer deleted successfully.";
        }
        else
        {
            TempData["ErrorMessage"] = error ?? "Could not delete the trainer.";
        }
        return RedirectToAction(nameof(Index));
    }
}
