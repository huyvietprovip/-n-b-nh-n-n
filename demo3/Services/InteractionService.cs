using demo3.Models;

namespace demo3.Services
{
    public class InteractionService : IInteractionService
    {
        private readonly ApplicationDbContext _db;

        public InteractionService(ApplicationDbContext db) { _db = db; }

        // Đổi tên hàm ở đây cho khớp với Interface
        public List<string> CheckSafety(string userId, List<int> drugIds)
        {
            List<string> warnings = new List<string>();

            // 1. Kiểm tra tương tác thuốc - thuốc (Drug-Drug)
            var drugInteractions = _db.DrugInteractions
                .Where(x => drugIds.Contains(x.DrugAId) && drugIds.Contains(x.DrugBId))
                .ToList();

            foreach (var item in drugInteractions)
            {
                warnings.Add($"CẢNH BÁO TƯƠNG TÁC: {item.Description} (Mức độ: {item.Severity})");
            }

            // 2. Kiểm tra thuốc với bệnh nền (Drug-Disease)
            var userDiseaseIds = _db.UserDiseases
                .Where(u => u.UserId == userId)
                .Select(u => u.DiseaseId)
                .ToList();

            var diseaseInteractions = _db.DrugDiseaseInteractions
                .Where(x => drugIds.Contains(x.DrugId) && userDiseaseIds.Contains(x.DiseaseId))
                .ToList();

            foreach (var item in diseaseInteractions)
            {
                warnings.Add($"CẢNH BÁO BỆNH NỀN: Thuốc này có thể không tốt cho bệnh nền của bạn. Lời khuyên: {item.Advice}");
            }

            return warnings;
        }
    }
}