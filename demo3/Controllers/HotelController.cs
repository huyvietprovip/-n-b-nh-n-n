using Microsoft.AspNetCore.Mvc;
using demo3.DataAccess;
using demo3.Models;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using System.Text;

namespace demo3.Controllers
{
    public class HotelController : Controller
    {
        private readonly ApplicationDbContext _db;

        public HotelController(ApplicationDbContext db)
        {
            _db = db;
        }

        // 🔥 normalize (Hàm loại bỏ dấu tiếng Việt để tìm kiếm chính xác)
        private string Normalize(string text)
        {
            if (string.IsNullOrEmpty(text)) return "";
            text = text.ToLower().Trim();
            var normalized = text.Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder();
            foreach (var c in normalized)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                {
                    sb.Append(c);
                }
            }
            return sb.ToString();
        }

        // ================= INDEX (Trang danh sách khách sạn) =================
        public IActionResult Index(
            string location,
            bool? wifi,
            bool? pool,
            bool? gym,
            bool? restaurant,
            bool? parking,
            string minPrice,
            string maxPrice
        )
        {
            // 1. Khởi tạo truy vấn (Dùng IQueryable để lọc tối ưu)
            var query = _db.Hotels.AsQueryable();

            // 🔎 LỌC THEO TIỆN NGHI
            if (wifi == true) query = query.Where(h => h.HasWifi);
            if (pool == true) query = query.Where(h => h.HasPool);
            if (gym == true) query = query.Where(h => h.HasGym);
            if (restaurant == true) query = query.Where(h => h.HasRestaurant);
            if (parking == true) query = query.Where(h => h.HasParking);

            // 🔎 LỌC THEO GIÁ
            if (!string.IsNullOrEmpty(minPrice))
            {
                var cleanMin = minPrice.Replace(".", "").Replace(",", "");
                if (decimal.TryParse(cleanMin, out decimal m)) query = query.Where(h => h.Price >= m);
            }

            if (!string.IsNullOrEmpty(maxPrice))
            {
                var cleanMax = maxPrice.Replace(".", "").Replace(",", "");
                if (decimal.TryParse(cleanMax, out decimal m)) query = query.Where(h => h.Price <= m);
            }

            // 2. Thực thi lấy danh sách về RAM để xử lý lọc Location (Vì hàm Normalize không chạy được trong SQL)
            var hotels = query.ToList();

            // 🔎 LỌC LOCATION (Xử lý tiếng Việt không dấu)
            if (!string.IsNullOrEmpty(location))
            {
                var keyword = Normalize(location);
                hotels = hotels
                    .Where(h => Normalize(h.Location).Contains(keyword))
                    .ToList();
            }

            // 🔥 Giữ trạng thái cho bộ lọc (State) hiển thị lại trên Form
            ViewBag.Location = location;
            ViewBag.MinPrice = minPrice;
            ViewBag.MaxPrice = maxPrice;

            return View(hotels);
        }

        // ================= DETAIL (Trang chi tiết trải nghiệm 360°) =================
        public IActionResult Detail(int id)
        {
            // ❗ CỰC KỲ QUAN TRỌNG: 
            // Phải dùng .Include(h => h.Images) để load danh sách ảnh 360 chi tiết từ bảng HotelImages
            // Nếu không có dòng này, Model.Images sẽ luôn NULL -> Giao diện báo "Đang cập nhật"
            var hotel = _db.Hotels
                .Include(h => h.Images)
                .FirstOrDefault(h => h.Id == id);

            if (hotel == null)
            {
                return NotFound();
            }

            // Tăng giá trị trải nghiệm nếu cần thiết (ví dụ đếm lượt xem)
            return View(hotel);
        }
    }
}