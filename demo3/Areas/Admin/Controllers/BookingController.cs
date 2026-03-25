using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using demo3.DataAccess;
using demo3.Models;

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

        // LIST
        public IActionResult Index()
        {
            var list = _db.Bookings.ToList();
            return View(list);
        }

        // DUYỆT
        public IActionResult Approve(int id)
        {
            var b = _db.Bookings.Find(id);

            if (b != null)
            {
                b.Status = "Approved";

                _db.Notifications.Add(new Notification
                {
                    UserId = b.UserId,
                    Title = "Đặt phòng đã được duyệt",
                    Message = $"Booking #{b.Id} đã được xác nhận!",
                    BookingId = b.Id,
                    CreatedAt = DateTime.Now
                });

                _db.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        // TỪ CHỐI
        public IActionResult Reject(int id)
        {
            var b = _db.Bookings.Find(id);

            if (b != null)
            {
                b.Status = "Rejected";

                _db.Notifications.Add(new Notification
                {
                    UserId = b.UserId,
                    Title = "Đặt phòng bị từ chối",
                    Message = $"Booking #{b.Id} đã bị từ chối",
                    BookingId = b.Id,
                    CreatedAt = DateTime.Now
                });

                _db.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}