namespace demo3.Models
{
    public class DrugDiseaseInteraction
    {
        public int Id { get; set; }
        public int DrugId { get; set; }
        public int DiseaseId { get; set; }
        public string Advice { get; set; } // Lời khuyên cho bệnh nhân
    }
}