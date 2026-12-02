using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PowerGym.Presentation.Data;

public class PlansController(PowerGymDbContext context) : Controller
{
    public async Task<IActionResult> Index()
    {
        var plans = await context.Plans.ToListAsync();
        return View(plans);
    }
     public async Task<IActionResult> Details(int id)
    {
        var plan = await context.Plans.FirstOrDefaultAsync(p => p.Id == id);
        if (plan == null)
        {
            return NotFound();
        }
        return View(plan);
    }
}
