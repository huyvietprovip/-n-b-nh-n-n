using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using demo3.DataAccess;
using demo3.Models;
using Microsoft.EntityFrameworkCore;
using demo3.Utilities; // Đảm bảo có namespace này để dùng SD.Role_Admin

namespace demo3.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")] // Chỉ Admin mới vào được trang quản lý
    public class BookingController : Controller
    {
        private readonly ApplicationDbContext _db;

        public BookingController(ApplicationDbContext db)
        {
            _db = db;
        }

        // 1. Trang danh sách đơn đặt phòng
        public async Task<IActionResult> Index()
        {
            var list = await _db.Bookings.OrderByDescending(x => x.CheckIn).ToListAsync();
            return View(list);
        }

        // 2. TRANG MÁY QUÉT (Cái này bạn đang thiếu dẫn đến lỗi 404)
        // URL: /Admin/Booking/Scan
        public IActionResult Scan()
        {
            return View();
        }

        // 3. DUYỆT & CẤP MÃ QR
        [HttpPost] // Nên dùng Post để bảo mật hơn
        public async Task<IActionResult> Approve(int id)
        {
            var b = await _db.Bookings.FirstOrDefaultAsync(x => x.Id == id);
            if (b == null) return NotFound();

            // Cho phép duyệt nếu đang chờ (Pending) hoặc đã thanh toán (Paid) tùy logic của bạn
            b.Status = "Approved";
            b.QrCodeToken = Guid.NewGuid().ToString();

            var notification = new Notification
            {
                UserId = b.UserId,
                Title = "🎟️ Vé điện tử đã sẵn sàng",
                Message = $"Đơn đặt phòng #{b.Id} hợp lệ. Mã QR của bạn đã được kích hoạt.",
                BookingId = b.Id,
                CreatedAt = DateTime.Now
            };

            _db.Notifications.Add(notification);
            await _db.SaveChangesAsync();

            TempData["success"] = "✅ Đã duyệt và tạo mã xác thực QR!";
            return RedirectToAction(nameof(Index));
        }

        // 4. TOOL CHECK THẬT GIẢ (VERIFY)
        // Link: /Admin/Booking/Verify?token=...
        [AllowAnonymous] // Quan trọng: Để điện thoại quét không cần đăng nhập lại Admin
        public async Task<IActionResult> Verify(string token)
        {
            if (string.IsNullOrEmpty(token))
            {
                ViewBag.Status = "Invalid";
                return View(null);
            }

            var booking = await _db.Bookings.FirstOrDefaultAsync(x => x.QrCodeToken == token);

            if (booking == null)
            {
                ViewBag.Status = "Fake"; // Vé giả
                return View(null);
            }

            if (booking.Status != "Approved")
            {
                ViewBag.Status = "InvalidStatus"; // Có trong DB nhưng trạng thái sai
                ViewBag.CurrentStatus = booking.Status;
                return View(booking);
            }

            ViewBag.Status = "Valid"; // Vé thật
            return View(booking);
        }

        // 5. TỪ CHỐI ĐƠN
        public async Task<IActionResult> Reject(int id)
        {
            var b = await _db.Bookings.FirstOrDefaultAsync(x => x.Id == id);
            if (b == null) return NotFound();

            b.Status = "Rejected";
            b.QrCodeToken = null;

            _db.Notifications.Add(new Notification
            {
                UserId = b.UserId,
                Title = "❌ Đơn đặt phòng bị từ chối",
                Message = $"Đơn #{b.Id} không được chấp nhận.",
                CreatedAt = DateTime.Now
            });

            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}