namespace PRN231.DTOs.Payment
{
    public class DepositRequest
    {
        public decimal Amount { get; set; }
        public string redirectUrl { get; set; }
    }
}
