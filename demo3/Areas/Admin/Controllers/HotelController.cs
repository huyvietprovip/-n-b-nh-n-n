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
        private readonly string _subFolder = Path.Combine("images", "camera360");

        public HotelController(ApplicationDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }

        public IActionResult Index() => View(_db.Hotels.ToList());

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Hotel obj, IFormFile thumbnailFile, List<IFormFile> galleryFiles)
        {
            if (!ModelState.IsValid) return View(obj);

            // 1. Lưu Ảnh đại diện 360 chính
            if (thumbnailFile != null)
            {
                obj.ThumbnailUrl = SaveFile(thumbnailFile);
            }

            // 2. Lưu bộ sưu tập ảnh 360 chi tiết
            if (galleryFiles != null && galleryFiles.Count > 0)
            {
                obj.Images = new List<HotelImage>();
                foreach (var file in galleryFiles)
                {
                    obj.Images.Add(new HotelImage { ImageUrl = SaveFile(file) });
                }
            }

            _db.Hotels.Add(obj);
            _db.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            var hotel = _db.Hotels.Include(h => h.Images).FirstOrDefault(h => h.Id == id);
            if (hotel == null) return NotFound();
            return View(hotel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Hotel obj, IFormFile thumbnailFile, List<IFormFile> galleryFiles)
        {
            var hotel = _db.Hotels.Include(h => h.Images).FirstOrDefault(h => h.Id == obj.Id);
            if (hotel == null) return NotFound();

            // Cập nhật thông tin cơ bản
            hotel.Name = obj.Name;
            hotel.Location = obj.Location;
            hotel.Price = obj.Price;
            hotel.OldPrice = obj.OldPrice;
            hotel.Description = obj.Description;
            hotel.HasWifi = obj.HasWifi;
            hotel.HasPool = obj.HasPool;
            hotel.HasGym = obj.HasGym;
            hotel.HasAirConditioner = obj.HasAirConditioner;
            hotel.HasParking = obj.HasParking;
            hotel.HasRestaurant = obj.HasRestaurant;
            hotel.HasReception24h = obj.HasReception24h;

            // 3. Cập nhật Ảnh đại diện mới
            if (thumbnailFile != null)
            {
                DeleteFile(hotel.ThumbnailUrl);
                hotel.ThumbnailUrl = SaveFile(thumbnailFile);
            }

            // 4. Cập nhật Gallery mới (Xóa cũ thêm mới)
            if (galleryFiles != null && galleryFiles.Count > 0)
            {
                if (hotel.Images != null)
                {
                    foreach (var img in hotel.Images) DeleteFile(img.ImageUrl);
                    hotel.Images.Clear();
                }
                else { hotel.Images = new List<HotelImage>(); }

                foreach (var file in galleryFiles)
                {
                    hotel.Images.Add(new HotelImage { ImageUrl = SaveFile(file) });
                }
            }

            _db.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        private string SaveFile(IFormFile file)
        {
            string uploadPath = Path.Combine(_env.WebRootPath, _subFolder);
            if (!Directory.Exists(uploadPath)) Directory.CreateDirectory(uploadPath);

            string fileName = "VR360_" + Guid.NewGuid() + Path.GetExtension(file.FileName);
            string filePath = Path.Combine(uploadPath, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                file.CopyTo(stream);
            }
            // SỬA TẠI ĐÂY: Bỏ dấu "/" ở đầu để lưu là "images/camera360/tên_file.jpg"
            return _subFolder.Replace("\\", "/") + "/" + fileName;
        }

        private void DeleteFile(string? path)
        {
            if (string.IsNullOrEmpty(path)) return;
            var fullPath = Path.Combine(_env.WebRootPath, path.TrimStart('/'));
            if (System.IO.File.Exists(fullPath)) System.IO.File.Delete(fullPath);
        }
    }
}