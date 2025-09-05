using PRN231_WebApp.DTOs.Enums;

namespace PRN231_WebApp.DTOs.Report
{
    public class ManageUserReportDTO
    {
        public Guid ReportId { get; set; }
        public Guid UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public int UserViolationCount { get; set; }
        public bool IsDocument { get; set; }
        public Guid ContentId { get; set; }
        public string ContentTitle { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public StatusCode StatusCode { get; set; } = StatusCode.Pending;
    }
}
