using Microsoft.AspNetCore.Mvc;
using demo3.DataAccess;
using demo3.Models;
using Microsoft.AspNetCore.Authorization;

namespace demo3.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class VoucherController : Controller
    {
        private readonly ApplicationDbContext _db;

        public VoucherController(ApplicationDbContext db)
        {
            _db = db;
        }

        // ================= LIST =================
        public IActionResult Index()
        {
            var list = _db.Vouchers
                .OrderByDescending(x => x.ExpiryDate)
                .ToList();

            return View(list);
        }

        // ================= CREATE =================
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Voucher v)
        {
            if (ModelState.IsValid)
            {
                v.IsActive = true;
                _db.Vouchers.Add(v);
                _db.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(v);
        }

        // ================= DETAIL (🔥 QUAN TRỌNG) =================
        public IActionResult Detail(int id)
        {
            var v = _db.Vouchers.FirstOrDefault(x => x.Id == id);

            if (v == null)
                return NotFound();

            return View(v);
        }

        // ================= DELETE =================
        public IActionResult Delete(int id)
        {
            var v = _db.Vouchers.Find(id);

            if (v != null)
            {
                _db.Vouchers.Remove(v);
                _db.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}