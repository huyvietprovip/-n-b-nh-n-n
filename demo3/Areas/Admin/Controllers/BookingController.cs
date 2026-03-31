using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using demo3.DataAccess;
using demo3.Models;
using Microsoft.EntityFrameworkCore;

namespace demo3.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class BookingController : Controller
    {
        private readonly ApplicationDbContext _db;

        public BookingController(ApplicationDbContext db)
        {
            _db = db;
        }

        // ================= LIST =================
        public IActionResult Index()
        {
            var list = _db.Bookings.ToList();
            return View(list);
        }

        // ================= APPROVE =================
        public IActionResult Approve(int id)
        {
            var b = _db.Bookings.FirstOrDefault(x => x.Id == id);

            if (b == null)
                return NotFound();

            // ❌ chưa thanh toán thì không cho duyệt
            if (b.Status != "Paid")
            {
                TempData["error"] = "⚠️ Khách chưa thanh toán!";
                return RedirectToAction("Index");
            }

            // ❌ tránh duyệt lại
            if (b.Status == "Approved")
            {
                TempData["error"] = "⚠️ Booking đã được duyệt!";
                return RedirectToAction("Index");
            }

            // 🔥 duyệt
            b.Status = "Approved";

            _db.Entry(b).State = EntityState.Modified;

            // 🎟 GỬI VÉ (CHỈ KHI APPROVE)
            _db.Notifications.Add(new Notification
            {
                UserId = b.UserId,
                Title = "🎟 Vé đã được xác nhận",
                Message = $"Booking #{b.Id} đã được duyệt. Vui lòng xuất trình QR khi nhận phòng.",
                BookingId = b.Id,
                CreatedAt = DateTime.Now
            });

            _db.SaveChanges();

            TempData["success"] = "✅ Đã duyệt booking + gửi vé!";

            return RedirectToAction("Index");
        }

        // ================= REJECT =================
        public IActionResult Reject(int id)
        {
            var b = _db.Bookings.FirstOrDefault(x => x.Id == id);

            if (b == null)
                return NotFound();

            // ❌ nếu đã duyệt thì không cho reject
            if (b.Status == "Approved")
            {
                TempData["error"] = "⚠️ Booking đã duyệt, không thể từ chối!";
                return RedirectToAction("Index");
            }

            // 🔥 từ chối
            b.Status = "Rejected";

            _db.Entry(b).State = EntityState.Modified;

            // ❌ KHÔNG GỬI VÉ
            // ✔ chỉ gửi thông báo từ chối
            _db.Notifications.Add(new Notification
            {
                UserId = b.UserId,
                Title = "❌ Đặt phòng bị từ chối",
                Message = $"Booking #{b.Id} đã bị từ chối. Vui lòng thử lại hoặc liên hệ hỗ trợ.",
                BookingId = b.Id,
                CreatedAt = DateTime.Now
            });

            _db.SaveChanges();

            TempData["success"] = "❌ Đã từ chối booking!";

            return RedirectToAction("Index");
        }
    }
}