using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using demo3.Services;
using demo3.Models;
using Microsoft.EntityFrameworkCore;

namespace demo3.Controllers
{
    [Authorize]
    public class InteractionController : Controller
    {
        private readonly IInteractionService _interactionService;
        private readonly ApplicationDbContext _db;

        public InteractionController(IInteractionService interactionService, ApplicationDbContext db)
        {
            _interactionService = interactionService;
            _db = db;
        }

        public IActionResult Index()
        {
            var drugDiseaseList = _db.DrugDiseaseInteractions.ToList();

            var map = drugDiseaseList
                .GroupBy(x => x.DrugId)
                .ToDictionary(g => g.Key, g => g.Select(x => x.DiseaseId).ToList());

            var vm = new InteractionIndexViewModel
            {
                Drugs = _db.Drugs.ToList(),
                Diseases = _db.Diseases.ToList(),
                DrugWarningDiseaseMap = map
            };
            return View(vm);
        }

        [HttpPost]
        public IActionResult Check(List<int> drugIds, List<int> diseaseIds)
        {
            if (drugIds == null || drugIds.Count < 2)
            {
                TempData["Error"] = "Vui lòng chọn ít nhất 2 loại thuốc để kiểm tra tương tác.";
                return RedirectToAction(nameof(Index));
            }

            string? userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                TempData["Error"] = "Không xác định được người dùng. Vui lòng đăng nhập lại.";
                return RedirectToAction(nameof(Index));
            }

            var results = _interactionService.CheckSafety(userId, drugIds);

            // Kiểm tra thêm thuốc vs bệnh nếu có chọn bệnh
            if (diseaseIds != null && diseaseIds.Count > 0)
            {
                var drugDiseaseWarnings = _db.DrugDiseaseInteractions
                    .Where(x => drugIds.Contains(x.DrugId) && diseaseIds.Contains(x.DiseaseId))
                    .ToList();

                foreach (var w in drugDiseaseWarnings)
                {
                    var drugName = _db.Drugs
                        .Where(d => d.Id == w.DrugId)
                        .Select(d => d.Name)
                        .FirstOrDefault();

                    var diseaseName = _db.Diseases
                        .Where(d => d.Id == w.DiseaseId)
                        .Select(d => d.Name)
                        .FirstOrDefault();

                    results.Add($"⚠️ {drugName} không phù hợp với bệnh {diseaseName}: {w.Advice}");
                }
            }

            var log = new AuditLog
            {
                UserId = userId,
                Action = "Kiểm tra tương tác toa thuốc",
                Timestamp = DateTime.Now,
                Result = results.Count > 0 ? "Phát hiện cảnh báo" : "An toàn"
            };
            _db.AuditLogs.Add(log);
            _db.SaveChanges();

            return View("Result", results);
        }
    }
}