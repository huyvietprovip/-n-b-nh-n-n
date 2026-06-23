namespace demo3.Models
{
    public class Prescription
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public DateTime CreatedDate { get; set; }
        public virtual ICollection<PrescriptionDetail> Details { get; set; }
    }

    public class PrescriptionDetail
    {
        public int Id { get; set; }
        public int PrescriptionId { get; set; }
        public int DrugId { get; set; }
        public string Dosage { get; set; } // Liều dùng
    }
}