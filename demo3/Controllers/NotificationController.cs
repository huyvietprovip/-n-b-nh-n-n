using Microsoft.AspNetCore.Mvc;
using demo3.DataAccess;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace demo3.Controllers
{
    [Authorize] // Chỉ người dùng đã đăng nhập mới xem được thông báo
    public class NotificationController : Controller
    {
        private readonly ApplicationDbContext _db;

        public NotificationController(ApplicationDbContext db)
        {
            _db = db;
        }

        // ================= DANH SÁCH THÔNG BÁO =================
        public IActionResult Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var list = _db.Notifications
                .Where(n => n.UserId == userId)
                .OrderByDescending(n => n.CreatedAt)
                .ToList();

            return View(list);
        }

        // ================= XEM VÉ ĐIỆN TỬ (QR CODE) =================
        // Đây là trang khách hàng sẽ mở ra để đưa cho lễ tân quét
        public async Task<IActionResult> ViewTicket(int bookingId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // Kiểm tra xem đơn đặt phòng này có đúng là của User này không và đã được duyệt chưa
            var booking = await _db.Bookings
                .FirstOrDefaultAsync(b => b.Id == bookingId && b.UserId == userId);

            if (booking == null) return NotFound();

            if (string.IsNullOrEmpty(booking.QrCodeToken))
            {
                TempData["error"] = "Vé chưa sẵn sàng hoặc chưa được duyệt!";
                return RedirectToAction(nameof(Index));
            }

            // Tạo đường dẫn tuyệt đối để nạp vào mã QR (Đây là link mà máy Admin sẽ quét)
            // Ví dụ: https://yourdomain.com/Admin/Booking/Verify?token=...
            string scheme = Request.Scheme;
            string host = Request.Host.Value;
            string verifyUrl = $"{scheme}://{host}/Admin/Booking/Verify?token={booking.QrCodeToken}";

            ViewBag.VerifyUrl = verifyUrl; // Truyền link này sang View để tạo ảnh QR

            return View(booking);
        }
    }
}