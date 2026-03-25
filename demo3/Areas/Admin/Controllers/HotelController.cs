using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using demo3.DataAccess;
using demo3.Models;
using Microsoft.EntityFrameworkCore;

namespace demo3.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class HotelController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly IWebHostEnvironment _env;

        public HotelController(ApplicationDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }

        // ================= LIST =================
        public IActionResult Index()
        {
            var hotels = _db.Hotels.ToList();
            return View(hotels);
        }

        // ================= DETAIL =================
        public IActionResult Detail(int id)
        {
            var hotel = _db.Hotels
                .Include(h => h.Images)
                .FirstOrDefault(h => h.Id == id);

            if (hotel == null)
                return NotFound();

            return View(hotel);
        }

        // ================= CREATE =================
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Hotel obj, IFormFile thumbnail, List<IFormFile> files)
        {
            if (!ModelState.IsValid)
                return View(obj);

            string uploadFolder = Path.Combine(_env.WebRootPath, "images");

            if (!Directory.Exists(uploadFolder))
                Directory.CreateDirectory(uploadFolder);

            // 🔥 thumbnail
            if (thumbnail != null && thumbnail.Length > 0)
            {
                string fileName = Guid.NewGuid() + Path.GetExtension(thumbnail.FileName);
                string filePath = Path.Combine(uploadFolder, fileName);

                using var stream = new FileStream(filePath, FileMode.Create);
                thumbnail.CopyTo(stream);

                obj.ThumbnailUrl = "/images/" + fileName;
            }

            _db.Hotels.Add(obj);
            _db.SaveChanges();

            // 🔥 gallery
            if (files != null && files.Count > 0)
            {
                foreach (var file in files)
                {
                    if (file.Length > 0)
                    {
                        string fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
                        string filePath = Path.Combine(uploadFolder, fileName);

                        using var stream = new FileStream(filePath, FileMode.Create);
                        file.CopyTo(stream);

                        _db.HotelImages.Add(new HotelImage
                        {
                            HotelId = obj.Id,
                            ImageUrl = "/images/" + fileName
                        });
                    }
                }

                _db.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        // ================= EDIT =================
        public IActionResult Edit(int id)
        {
            var hotel = _db.Hotels
                .Include(h => h.Images)
                .FirstOrDefault(h => h.Id == id);

            if (hotel == null) return NotFound();

            return View(hotel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Hotel obj, IFormFile thumbnail, List<IFormFile> files)
        {
            var hotel = _db.Hotels
                .Include(h => h.Images)
                .FirstOrDefault(h => h.Id == obj.Id);

            if (hotel == null) return NotFound();

            string uploadFolder = Path.Combine(_env.WebRootPath, "images");

            if (!Directory.Exists(uploadFolder))
                Directory.CreateDirectory(uploadFolder);

            // 🔥 UPDATE DATA
            hotel.Name = obj.Name;
            hotel.Location = obj.Location;
            hotel.Price = obj.Price;
            hotel.OldPrice = obj.OldPrice;
            hotel.Description = obj.Description;

            hotel.HasWifi = obj.HasWifi;
            hotel.HasPool = obj.HasPool;
            hotel.HasGym = obj.HasGym;
            hotel.HasRestaurant = obj.HasRestaurant;
            hotel.HasParking = obj.HasParking;
            hotel.HasAirConditioner = obj.HasAirConditioner;
            hotel.HasElevator = obj.HasElevator;
            hotel.HasReception24h = obj.HasReception24h;

            // 🔥 UPDATE THUMBNAIL
            if (thumbnail != null && thumbnail.Length > 0)
            {
                string fileName = Guid.NewGuid() + Path.GetExtension(thumbnail.FileName);
                string filePath = Path.Combine(uploadFolder, fileName);

                using var stream = new FileStream(filePath, FileMode.Create);
                thumbnail.CopyTo(stream);

                hotel.ThumbnailUrl = "/images/" + fileName;
            }

            // 🔥 ADD ẢNH CHI TIẾT
            if (files != null && files.Count > 0)
            {
                foreach (var file in files)
                {
                    if (file.Length > 0)
                    {
                        string fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
                        string filePath = Path.Combine(uploadFolder, fileName);

                        using var stream = new FileStream(filePath, FileMode.Create);
                        file.CopyTo(stream);

                        _db.HotelImages.Add(new HotelImage
                        {
                            HotelId = hotel.Id,
                            ImageUrl = "/images/" + fileName
                        });
                    }
                }
            }

            _db.SaveChanges();

            return RedirectToAction("Index");
        }

        // ================= DELETE =================
        public IActionResult Delete(int id)
        {
            var hotel = _db.Hotels.Find(id);

            if (hotel == null)
                return NotFound();

            _db.Hotels.Remove(hotel);
            _db.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}