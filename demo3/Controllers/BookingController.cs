using Microsoft.AspNetCore.Mvc;
using demo3.DataAccess;
using demo3.Models;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;

namespace demo3.Controllers
{
    [Authorize] // 🔥 bắt buộc login
    public class BookingController : Controller
    {
        private readonly ApplicationDbContext _db;

        public BookingController(ApplicationDbContext db)
        {
            _db = db;
        }

        // ================= CREATE GET =================
        public IActionResult Create(int hotelId)
        {
            var hotel = _db.Hotels.FirstOrDefault(h => h.Id == hotelId);

            if (hotel == null)
                return NotFound();

            ViewBag.HotelId = hotel.Id;
            ViewBag.HotelName = hotel.Name;
            ViewBag.Price = hotel.Price;

            return View();
        }

        // ================= CREATE POST =================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Booking model)
        {
            var hotel = _db.Hotels.FirstOrDefault(h => h.Id == model.HotelId);

            if (hotel == null)
                return NotFound();

            // 🔥 validate model
            if (!ModelState.IsValid)
            {
                ViewBag.HotelId = hotel.Id;
                ViewBag.HotelName = hotel.Name;
                ViewBag.Price = hotel.Price;
                return View(model);
            }

            // 🔥 validate ngày
            if (model.CheckIn == null || model.CheckOut == null || model.CheckOut <= model.CheckIn)
            {
                ModelState.AddModelError("", "Ngày không hợp lệ");

                ViewBag.HotelId = hotel.Id;
                ViewBag.HotelName = hotel.Name;
                ViewBag.Price = hotel.Price;

                return View(model);
            }

            // 🔥 lưu user id
            model.UserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            int days = (model.CheckOut.Value - model.CheckIn.Value).Days;

            if (days <= 0)
            {
                ModelState.AddModelError("", "Số ngày phải lớn hơn 0");
                return View(model);
            }

            model.TotalPrice = days * hotel.Price;

            // 🔥 STATUS CHUẨN
            model.Status = "Pending"; // = chờ thanh toán

            _db.Bookings.Add(model);
            _db.SaveChanges();

            // 🔥 QUAN TRỌNG: chuyển sang PAYMENT
            return RedirectToAction("Index", "Payment", new { bookingId = model.Id });
        }

        // ================= DETAIL =================
        public IActionResult Detail(int id)
        {
            var booking = _db.Bookings.FirstOrDefault(b => b.Id == id);

            if (booking == null)
                return NotFound();

            var hotel = _db.Hotels.FirstOrDefault(h => h.Id == booking.HotelId);

            ViewBag.HotelName = hotel?.Name;

            return View(booking);
        }
    }
}