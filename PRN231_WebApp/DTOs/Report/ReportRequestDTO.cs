using System.ComponentModel.DataAnnotations;

namespace PRN231_WebApp.DTOs.Report
{
    public class ReportRequestDto
    {
        public Guid TargetId { get; set; }
        [Required(ErrorMessage = "Nội dung mô tả không được để trống")]
        public string Description { get; set; } = string.Empty;
    }
}