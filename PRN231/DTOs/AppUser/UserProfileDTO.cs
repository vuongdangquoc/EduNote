namespace PRN231.DTOs.AppUser
{
    public class UserProfileDTO
    {
        public Guid Id { get; set; }
        public string Username { get; set; } = "";
        public string Email { get; set; } = "";
        public string? BankAccount { get; set; }
        public string? BankNumber { get; set; }
        public bool IsActive { get; set; }
        public bool IsEmailConfirmed { get; set; }
        // Ví rút
        public decimal DepositWallet { get; set; } = 0.0m;
        // Ví nạp
        public decimal WithdrawWallet { get; set; } = 0.0m;
        // Yêu cầu
        public bool IsRequest { get; set; } = false;
    }
}
