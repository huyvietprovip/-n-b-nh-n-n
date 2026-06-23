using demo3.Models;
using demo3.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace demo3.Controllers
{
    [Authorize]
    public class DrugController : Controller
    {
        private readonly IDrugRepository _drugRepo;

        // Dependency Injection: Tự động truyền Repository vào
        public DrugController(IDrugRepository drugRepo) { _drugRepo = drugRepo; }

        public IActionResult Index()
        {
            var drugs = _drugRepo.GetAll();
            return View(drugs);
        }
    }
}
