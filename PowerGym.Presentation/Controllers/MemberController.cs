using Microsoft.AspNetCore.Mvc;
using PowerGym.Business.Services.Members;
using PowerGym.Business.ViewModels.Members;

namespace PowerGym.Presentation.Controllers;

public class MemberController(IMemberService memberService) : Controller
{
    private readonly IMemberService _memberService = memberService;

    public async Task<IActionResult> Index()
    {
        var members = await _memberService.GetAllAsync();
        return View(members);
    }

    public async Task<IActionResult> Details(int id)
    {
        var member = await _memberService.GetDetailsAsync(id);
        if (member is null)
        {
            return NotFound();
        }
        return View(member);
    }

    public IActionResult Create()
    {
        return View(new CreateMemberViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateMemberViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            ModelState.AddModelError("", "Please correct the errors and try again.");
            return View(vm);
        }

        var (succeeded, error) = await _memberService.CreateAsync(vm);
        if (!succeeded)
        {
            ModelState.AddModelError("", error ?? "Could not create the member.");
            return View(vm);
        }

        TempData["SuccessMessage"] = "Member created successfully.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var member = await _memberService.GetForEditAsync(id);
        if (member is null)
        {
            return NotFound();
        }
        return View(member);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(EditMemberViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            ModelState.AddModelError("", "Please correct the errors and try again.");
            return View(vm);
        }

        var (succeeded, error) = await _memberService.UpdateAsync(vm);
        if (!succeeded)
        {
            ModelState.AddModelError("", error ?? "Could not update the member.");
            return View(vm);
        }

        TempData["SuccessMessage"] = "Member updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var (succeeded, error) = await _memberService.DeleteAsync(id);
        if (succeeded)
        {
            TempData["SuccessMessage"] = "Member deleted successfully.";
        }
        else
        {
            TempData["ErrorMessage"] = error ?? "Could not delete the member.";
        }
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> HealthRecord(int id)
    {
        var record = await _memberService.GetHealthRecordAsync(id);
        if (record is null)
        {
            return NotFound();
        }
        return View(record);
    }
}
