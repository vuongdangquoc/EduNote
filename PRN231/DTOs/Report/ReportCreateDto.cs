using PRN231.Models.Enums;

namespace PRN231.DTOs.Report
{
    public class ReportCreateDto
    {
        public Guid TargetId { get; set; }
        public string Description { get; set; } = string.Empty;
    }
}