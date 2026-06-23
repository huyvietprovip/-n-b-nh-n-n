namespace demo3.Services
{
    public interface IInteractionService
    {
        // Tên hàm phải là CheckSafety
        List<string> CheckSafety(string userId, List<int> drugIds);
    }
}