using PRN231.Models.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace PRN231.DTOs.Report
{
	public class UpdateReportDto
	{
		public StatusCode StatusCode { get; set; } = StatusCode.Pending;
		public Guid? ModeratorID { get; set; }
		public string? ModeratorNote { get; set; }
		public DateTime? UpdatedAt { get; set; }
	}
}
