namespace PRN231_WebApp.DTOs.AppUser
{
    public class ManageUsersDTO
    {
        public Guid Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public int ReportViolationCount { get; set; }
        public DateTime? ReportBanUntil { get; set; }
        public bool IsActive { get; set; }
    }
}
