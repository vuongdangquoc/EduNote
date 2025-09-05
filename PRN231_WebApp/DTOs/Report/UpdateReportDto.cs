using PRN231_WebApp.DTOs.Enums;
namespace PRN231_WebApp.DTOs.Report
{
	public class UpdateReportDto
	{
		public StatusCode StatusCode { get; set; } = StatusCode.Pending;
		public Guid? ModeratorID { get; set; }
		public string? ModeratorNote { get; set; }
		public DateTime? UpdatedAt { get; set; }
	}
}
