namespace demo3.Models
{
    public class AdminOverviewViewModel
    {
        public int TotalPatients { get; set; }
        public int TotalDrugs { get; set; }
        public int TotalInteractionChecks { get; set; }
        public int WarningsFoundCount { get; set; }
    }

    public class PatientEditViewModel
    {
        public string Id { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }

        // Chỉ số sức khỏe mới nhất (để hiển thị trong form sửa)
        public int HeartRate { get; set; }
        public string BloodPressure { get; set; } = string.Empty;
        public double Weight { get; set; }
        public double Temperature { get; set; }
    }

    public class DrugEditViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string ActiveIngredient { get; set; } = string.Empty;
    }
}