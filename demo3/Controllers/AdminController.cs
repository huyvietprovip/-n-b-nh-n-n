using demo3.Models;
using demo3.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace demo3.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly IDrugRepository _drugRepo;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _db;

        public AdminController(
            IDrugRepository drugRepo,
            UserManager<ApplicationUser> userManager,
            ApplicationDbContext db)
        {
            _drugRepo = drugRepo;
            _userManager = userManager;
            _db = db;
        }

        public async Task<IActionResult> Dashboard()
        {
            var overview = new AdminOverviewViewModel
            {
                TotalPatients = (await _userManager.GetUsersInRoleAsync("Patient")).Count,
                TotalDrugs = _drugRepo.GetAll().Count(),
                TotalInteractionChecks = _db.AuditLogs.Count(),
                WarningsFoundCount = _db.AuditLogs.Count(x => x.Result == "Phát hiện cảnh báo")
            };

            ViewBag.Overview = overview;
            return View();
        }

        // ===================== BỆNH NHÂN (AJAX JSON) =====================
        [HttpGet]
        public async Task<IActionResult> GetPatients()
        {
            var patientUsers = await _userManager.GetUsersInRoleAsync("Patient");
            var userIds = patientUsers.Select(u => u.Id).ToList();

            // Lấy chỉ số sức khỏe mới nhất của từng user trong 1 lần truy vấn
            var latestVitals = _db.VitalSigns
                .Where(v => userIds.Contains(v.UserId))
                .GroupBy(v => v.UserId)
                .Select(g => g.OrderByDescending(v => v.RecordedAt).First())
                .ToList()
                .ToDictionary(v => v.UserId);

            var list = patientUsers.Select(u =>
            {
                latestVitals.TryGetValue(u.Id, out var vital);
                return new PatientEditViewModel
                {
                    Id = u.Id,
                    FullName = u.FullName ?? "",
                    Email = u.Email ?? "",
                    PhoneNumber = u.PhoneNumber,
                    HeartRate = vital?.HeartRate ?? 0,
                    BloodPressure = vital?.BloodPressure ?? "",
                    Weight = vital?.Weight ?? 0,
                    Temperature = vital?.Temperature ?? 0
                };
            }).ToList();

            return Json(list);
        }

        [HttpPost]
        public async Task<IActionResult> EditPatient(PatientEditViewModel model)
        {
            var user = await _userManager.FindByIdAsync(model.Id);
            if (user == null)
            {
                return Json(new { success = false, message = "Không tìm thấy bệnh nhân." });
            }

            user.FullName = model.FullName;
            user.PhoneNumber = model.PhoneNumber;

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                return Json(new { success = false, message = string.Join(", ", result.Errors.Select(e => e.Description)) });
            }

            // Mỗi lần Admin lưu, tạo 1 bản ghi VitalSign mới (giữ lịch sử theo thời gian)
            var vital = new VitalSign
            {
                UserId = user.Id,
                HeartRate = model.HeartRate,
                BloodPressure = model.BloodPressure,
                Weight = model.Weight,
                Temperature = model.Temperature,
                RecordedAt = DateTime.Now
            };
            _db.VitalSigns.Add(vital);
            await _db.SaveChangesAsync();

            return Json(new { success = true });
        }

        [HttpPost]
        public async Task<IActionResult> DeletePatient(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return Json(new { success = false, message = "Không tìm thấy bệnh nhân." });
            }

            var result = await _userManager.DeleteAsync(user);
            if (!result.Succeeded)
            {
                return Json(new { success = false, message = string.Join(", ", result.Errors.Select(e => e.Description)) });
            }

            return Json(new { success = true });
        }

        // ===================== THUỐC (AJAX JSON) =====================
        [HttpGet]
        public IActionResult GetDrugs()
        {
            var drugs = _drugRepo.GetAll().Select(d => new DrugEditViewModel
            {
                Id = d.Id,
                Name = d.Name,
                ActiveIngredient = d.ActiveIngredient
            }).ToList();

            return Json(drugs);
        }

        [HttpPost]
        public IActionResult CreateDrug(DrugEditViewModel model)
        {
            if (string.IsNullOrWhiteSpace(model.Name))
            {
                return Json(new { success = false, message = "Tên thuốc không được để trống." });
            }

            var drug = new Drug
            {
                Name = model.Name,
                ActiveIngredient = model.ActiveIngredient
            };

            _drugRepo.Add(drug);
            _drugRepo.Save();

            return Json(new { success = true });
        }

        [HttpPost]
        public IActionResult EditDrug(DrugEditViewModel model)
        {
            var existing = _drugRepo.GetById(model.Id);
            if (existing == null)
            {
                return Json(new { success = false, message = "Không tìm thấy thuốc." });
            }

            existing.Name = model.Name;
            existing.ActiveIngredient = model.ActiveIngredient;

            _drugRepo.Update(existing);
            _drugRepo.Save();

            return Json(new { success = true });
        }

        [HttpPost]
        public IActionResult DeleteDrug(int id)
        {
            _drugRepo.Delete(id);
            _drugRepo.Save();
            return Json(new { success = true });
        }

        // ===================== BÁO CÁO =====================
        [HttpGet]
        public IActionResult GetReportLogs()
        {
            var logs = _db.AuditLogs
                .OrderByDescending(x => x.Timestamp)
                .Take(50)
                .Select(x => new
                {
                    x.UserId,
                    x.Action,
                    Timestamp = x.Timestamp.ToString("dd/MM/yyyy HH:mm"),
                    x.Result
                })
                .ToList();

            return Json(logs);
        }
    }
}