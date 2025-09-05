namespace PRN231.DTOs.AppUser
{
    public class AppUserWithdrawalDTO
    {
        public Guid Id { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string BankAccount { get; set; }
        public string BankNumber { get; set; }
        public decimal WithdrawWallet { get; set; } // Số tiền muốn rút
    }
}
