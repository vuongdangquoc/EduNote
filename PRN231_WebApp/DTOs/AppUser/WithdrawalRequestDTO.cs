namespace PRN231_WebApp.DTOs.AppUser
{
    public class WithdrawalRequestDTO
    {
        public Guid Id { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string BankAccount { get; set; }
        public string BankNumber { get; set; }
        public decimal WithdrawWallet { get; set; }
    }
}
