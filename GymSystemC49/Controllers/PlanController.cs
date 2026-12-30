using GymSystemC49.MyGymDbContext;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymSystemC49.Controllers
{
    public class PlanController : Controller
    {
        private readonly GymDbContext dbContext = new GymDbContext();

        public async Task<IActionResult> Index()
        {
            var plans = await dbContext.Plans.ToListAsync();

            return View(plans);
        }
    }
}
