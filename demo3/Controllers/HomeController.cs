using demo3.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace demo3.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;

        public HomeController(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);

            var latestVital = _db.VitalSigns
                .Where(v => v.UserId == user!.Id)
                .OrderByDescending(v => v.RecordedAt)
                .FirstOrDefault();

            var vm = new HomeDashboardViewModel
            {
                PatientName = user?.FullName ?? user?.UserName ?? "",
                HeartRate = latestVital?.HeartRate ?? 0,
                BloodPressure = latestVital?.BloodPressure ?? "",
                Weight = latestVital?.Weight ?? 0,
                Temperature = latestVital?.Temperature ?? 0
            };

            return View(vm);
        }

        public IActionResult Privacy() => View();
    }
}