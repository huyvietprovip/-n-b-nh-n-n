using System.ComponentModel.DataAnnotations;

namespace demo3.Models
{
    public class VitalSign
    {
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        public int HeartRate { get; set; }           // bpm
        public string BloodPressure { get; set; } = string.Empty; // ví dụ "120/80"
        public double Weight { get; set; }            // kg
        public double Temperature { get; set; }        // °C

        public DateTime RecordedAt { get; set; } = DateTime.Now;

        public virtual ApplicationUser? User { get; set; }
    }
}