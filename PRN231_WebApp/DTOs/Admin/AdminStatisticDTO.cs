namespace PRN231_WebApp.DTOs.Admin
{
    public class AdminStatisticDTO
    {
        public int TotalUsers { get; set; }
        public int TotalFreeUsers { get; set; }
        public int TotalPremiumUsers { get; set; }
        public decimal TotalPremiumRevenue { get; set; }
        public decimal TotalDocumentRevenue { get; set; }
        public int TotalReports { get; set; }
        public int TotalRemovedSets { get; set; }
        public int TotalRemovedDocuments { get; set; }
        public int TotalLockedUsers { get; set; }
        public int TotalDeletedUsers { get; set; }
        public List<ModActionDto> ModeratorActions { get; set; }
    }

    public class ModActionDto
    {
        public Guid ModeratorId { get; set; }
        public string ModeratorName { get; set; }
        public int RemoveDocument { get; set; }
        public int RemoveSet { get; set; }
        public int LockUser { get; set; }
        public int DeleteUser { get; set; }
    }
}
