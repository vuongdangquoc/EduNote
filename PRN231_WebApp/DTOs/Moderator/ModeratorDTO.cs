namespace PRN231_WebApp.DTOs.Moderator
{
    public class ModeratorDTO
    {
        public Guid Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class ModeratorActivityDto
    {
        public Guid ModeratorId { get; set; }
        public string ModeratorName { get; set; } = string.Empty;
        public int TotalActions { get; set; }
        public int RemoveDocument { get; set; }
        public int RemoveSet { get; set; }
        public int LockUser { get; set; }
        public int DeleteUser { get; set; }
        public int ApproveDocument { get; set; }
        public int ApproveSet { get; set; }
        public int RejectDocument { get; set; }
        public int RejectSet { get; set; }
        public int MarkReportInvalid { get; set; }
    }

}
