using Microsoft.AspNetCore.Mvc;
using demo3.DataAccess;
using demo3.Models;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace demo3.Controllers
{
    [Authorize]
    public class PaymentController : Controller
    {
        private readonly ApplicationDbContext _db;

        public PaymentController(ApplicationDbContext db)
        {
            _db = db;
        }

        // ================= PAYMENT PAGE =================
        public IActionResult Index(int bookingId, string? method)
        {
            var booking = _db.Bookings.FirstOrDefault(b => b.Id == bookingId);

            if (booking == null)
                return NotFound();

            if (booking.Status == "Approved")
                return RedirectToAction("Index", "Hotel");

            ViewBag.Method = method ?? "hotel";

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // 🔥 CHỈ LẤY VOUCHER CỦA USER
            var vouchers = _db.UserVouchers
                .Where(x => x.UserId == userId)
                .Select(x => x.Voucher)
                .Where(v => v.IsActive && v.ExpiryDate > DateTime.Now)
                .ToList();

            ViewBag.Vouchers = vouchers;

            return View(booking);
        }

        // ================= APPLY VOUCHER =================
        public IActionResult ApplyVoucher(int bookingId, string code, string? method)
        {
            var booking = _db.Bookings.FirstOrDefault(b => b.Id == bookingId);

            if (booking == null)
                return NotFound();

            var voucher = _db.Vouchers.FirstOrDefault(v => v.Code == code);

            if (voucher == null)
            {
                TempData["error"] = "❌ Mã không hợp lệ!";
                return RedirectToAction("Index", new { bookingId, method });
            }

            // ❌ chỉ cho 1 voucher
            if (booking.VoucherId != null)
            {
                TempData["error"] = "⚠️ Chỉ được dùng 1 voucher!";
                return RedirectToAction("Index", new { bookingId, method });
            }

            // ❌ check trạng thái booking
            if (booking.Status == "Paid" || booking.Status == "Approved")
            {
                return RedirectToAction("Index", new { bookingId, method });
            }

            // ❌ check hết hạn
            if (voucher.ExpiryDate < DateTime.Now)
            {
                TempData["error"] = "❌ Voucher đã hết hạn!";
                return RedirectToAction("Index", new { bookingId, method });
            }

            decimal originalPrice = booking.TotalPrice;

            // 🔥 APPLY
            if (voucher.IsPercent)
                booking.TotalPrice -= booking.TotalPrice * voucher.DiscountValue / 100;
            else
                booking.TotalPrice -= voucher.DiscountValue;

            if (booking.TotalPrice < 0)
                booking.TotalPrice = 0;

            // 🔥 LƯU VOUCHER
            booking.VoucherId = voucher.Id;

            _db.SaveChanges();

            TempData["original"] = originalPrice.ToString();
            TempData["voucher"] = voucher.Code;
            TempData["success"] = "✅ Áp voucher thành công!";

            return RedirectToAction("Index", new { bookingId, method });
        }

        // ================= CONFIRM PAYMENT =================
        public IActionResult ConfirmPayment(int bookingId)
        {
            var booking = _db.Bookings.FirstOrDefault(b => b.Id == bookingId);

            if (booking == null)
                return NotFound();

            if (booking.Status == "Paid" || booking.Status == "Approved")
                return RedirectToAction("Index", "Hotel");

            booking.Status = "Paid";

            // 🔥 XÓA VOUCHER KHỎI USER SAU KHI DÙNG
            if (booking.VoucherId != null)
            {
                var userVoucher = _db.UserVouchers
                    .FirstOrDefault(x =>
                        x.UserId == booking.UserId &&
                        x.VoucherId == booking.VoucherId);

                if (userVoucher != null)
                {
                    _db.UserVouchers.Remove(userVoucher);
                }
            }

            _db.SaveChanges();

            TempData["success"] = "💳 Thanh toán thành công!";

            return RedirectToAction("Index", "Hotel");
        }
    }
}