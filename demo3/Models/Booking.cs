using System;
using System.ComponentModel.DataAnnotations;

namespace demo3.Models
{
    public class Booking
    {
        public int Id { get; set; }

        public string? Name { get; set; }

        public string? CCCD { get; set; }

        public string? Email { get; set; }

        public string? Phone { get; set; }

        public DateTime? CheckIn { get; set; }
        public DateTime? CheckOut { get; set; }

        public int HotelId { get; set; }

        public decimal TotalPrice { get; set; }

        public string Status { get; set; } = "Pending";

        public string? UserId { get; set; }

        // 🔥 THÊM DÒNG NÀY
        public int? VoucherId { get; set; }
        public string? QrCodeToken { get; set; }
    }
}