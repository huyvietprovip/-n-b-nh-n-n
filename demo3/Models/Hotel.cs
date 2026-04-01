using System.ComponentModel.DataAnnotations;

namespace demo3.Models
{
    public class Hotel
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = "";

        [Required]
        public string Location { get; set; } = "";

        public decimal Price { get; set; }
        public decimal? OldPrice { get; set; }

        // 🔥 ảnh đại diện
        public string? ThumbnailUrl { get; set; }

        // 🔥 mô tả
        public string? Description { get; set; }

        public double Rating { get; set; } = 8.0;

        // 🔥 tiện nghi
        public bool HasWifi { get; set; }
        public bool HasPool { get; set; }
        public bool HasGym { get; set; }

        public bool HasAirConditioner { get; set; }
        public bool HasParking { get; set; }
        public bool HasRestaurant { get; set; }
        public bool HasElevator { get; set; }
        public bool HasReception24h { get; set; }

        // 🔥 ảnh chi tiết
        public List<HotelImage>? Images { get; set; }
        public string? Image360Url { get; set; }
    }
}