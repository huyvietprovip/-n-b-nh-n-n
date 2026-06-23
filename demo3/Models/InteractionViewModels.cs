namespace demo3.Models
{
    public class InteractionIndexViewModel
    {
        public IEnumerable<Drug> Drugs { get; set; } = new List<Drug>();
        public IEnumerable<Disease> Diseases { get; set; } = new List<Disease>();
        // DrugId -> danh sách DiseaseId mà thuốc đó CÓ CẢNH BÁO
        public Dictionary<int, List<int>> DrugWarningDiseaseMap { get; set; } = new();
    }
}