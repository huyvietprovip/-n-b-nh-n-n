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

        // 🔥 normalize (không phân biệt dấu + hoa thường)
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

        // ================= INDEX =================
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
            var hotels = _db.Hotels
                .Include(h => h.Images)
                .ToList();

            // 🔎 SEARCH LOCATION
            if (!string.IsNullOrEmpty(location))
            {
                var keyword = Normalize(location);

                hotels = hotels
                    .Where(h => Normalize(h.Location).Contains(keyword))
                    .ToList();
            }

            // 🔎 TIỆN NGHI
            if (wifi == true)
                hotels = hotels.Where(h => h.HasWifi).ToList();

            if (pool == true)
                hotels = hotels.Where(h => h.HasPool).ToList();

            if (gym == true)
                hotels = hotels.Where(h => h.HasGym).ToList();

            if (restaurant == true)
                hotels = hotels.Where(h => h.HasRestaurant).ToList();

            if (parking == true)
                hotels = hotels.Where(h => h.HasParking).ToList();

            // 🔥 FIX GIÁ (QUAN TRỌNG)
            decimal? min = null;
            decimal? max = null;

            if (!string.IsNullOrEmpty(minPrice))
            {
                minPrice = minPrice.Replace(".", "").Replace(",", "");
                if (decimal.TryParse(minPrice, out decimal m))
                    min = m;
            }

            if (!string.IsNullOrEmpty(maxPrice))
            {
                maxPrice = maxPrice.Replace(".", "").Replace(",", "");
                if (decimal.TryParse(maxPrice, out decimal m))
                    max = m;
            }

            if (min != null)
                hotels = hotels.Where(h => h.Price >= min).ToList();

            if (max != null)
                hotels = hotels.Where(h => h.Price <= max).ToList();

            // 🔥 giữ state
            ViewBag.Location = location;
            ViewBag.MinPrice = minPrice;
            ViewBag.MaxPrice = maxPrice;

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
    }
}