namespace PRN231.DTOs.AppUser
{
    public class UpdateAccountRequestDTO
    {
        public Guid Id { get; set; }  // gửi kèm từ session
        public string? NewEmail { get; set; }
        public string? CurrentPassword { get; set; }
        public string? NewPassword { get; set; }
        public string? BankAccount { get; set; }
        public string? BankNumber { get; set; }

        public bool HasPassword { get; set; }
    }

}
