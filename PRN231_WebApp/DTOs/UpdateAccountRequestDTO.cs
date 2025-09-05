namespace PRN231_WebApp.DTOs
{
    public class UpdateAccountRequestDTO
    {
        public Guid Id { get; set; }
        public string? NewEmail { get; set; }
        public string? CurrentPassword { get; set; }
        public string? NewPassword { get; set; }
        public string? BankAccount { get; set; }
        public string? BankNumber { get; set; }
    }

}
