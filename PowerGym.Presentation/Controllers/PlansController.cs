using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PowerGym.DataAccess.Data;
namespace PowerGym.Presentation.Controllers;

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
