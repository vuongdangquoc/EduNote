using PRN231.Models.Enums;

namespace PRN231.DTOs.Report
{
    public class ReportRequestDto
    {
        public Guid? TargetId { get; set; }
        public ReportType ReportType { get; set; }
        public bool IsDocument { get; set; }
        public string? Description { get; set; }
    }

}
