using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace demo3.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string? FullName { get; set; }
        // Một User có thể có nhiều bệnh nền
        public virtual ICollection<UserDisease> UserDiseases { get; set; }
    }

    // Bảng phụ để map User với Disease (Many-to-Many)
    public class UserDisease
    {
        [Key, Column(Order = 0)]
        public string UserId { get; set; }

        [Key, Column(Order = 1)]
        public int DiseaseId { get; set; }

        // Navigation properties
        public virtual ApplicationUser User { get; set; }
        public virtual Disease Disease { get; set; }
    }
}