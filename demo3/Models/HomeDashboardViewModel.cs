namespace demo3.Models
{
    public class HomeDashboardViewModel
    {
        public string PatientName { get; set; } = "";
        public string TodayLabel { get; set; } = "";
        public string TodayShort { get; set; } = "";
        public int DosesTaken { get; set; }
        public int DosesTotal { get; set; }
        public int ProgressPercent => DosesTotal == 0 ? 0 : (int)Math.Round(DosesTaken * 100.0 / DosesTotal);

        public int HeartRate { get; set; }
        public string BloodPressure { get; set; } = "";
        public double Weight { get; set; }
        public double Temperature { get; set; }

        public List<MedicationScheduleItem> Schedule { get; set; } = new();
        public AppointmentInfo? NextAppointment { get; set; }
    }

    public class MedicationScheduleItem
    {
        public string DrugName { get; set; } = "";
        public string Dose { get; set; } = "";
        public string Time { get; set; } = "";
        public string Status { get; set; } = ""; // "Hoàn tất", "Đã uống", "Chưa uống"
    }

    public class AppointmentInfo
    {
        public string Date { get; set; } = "";
        public string Time { get; set; } = "";
        public string DoctorName { get; set; } = "";
        public string ClinicName { get; set; } = "";
    }
}