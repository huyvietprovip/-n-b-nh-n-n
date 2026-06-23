namespace demo3.Models
{
    public class DrugInteraction
    {
        public int Id { get; set; }
        public int DrugAId { get; set; }
        public int DrugBId { get; set; }
        public string Severity { get; set; } = string.Empty; // Nguy hiểm, Cảnh báo
        public string Description { get; set; } = string.Empty;
    }
}