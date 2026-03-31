namespace demo3.Models
{
    public class Voucher
    {
        public int Id { get; set; }

        public string Code { get; set; } = "";

        public decimal DiscountValue { get; set; } // số tiền giảm

        public bool IsPercent { get; set; } = false;

        public DateTime ExpiryDate { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
