namespace demo3.Models
{
    public class UserVoucher
    {
        public int Id { get; set; }

        public string UserId { get; set; } = "";

        public int VoucherId { get; set; }

        public bool IsUsed { get; set; } = false;

        public Voucher? Voucher { get; set; }
    }
}
