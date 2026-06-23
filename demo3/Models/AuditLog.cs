namespace demo3.Models
{
    public class AuditLog
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public string Action { get; set; } // "Check", "Login", "Update Profile"
        public DateTime Timestamp { get; set; }
        public string Result { get; set; }
    }
}