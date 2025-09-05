using PRN231.Models.Enums;

namespace PRN231.DTOs.Report
{
	public class SystemErrorResponseDTO
	{
		public Guid Id { get; set; }
		public string UserName { get; set; }
		public string? ModeratorName { get; set; }
		public string Description { get; set; }
		public StatusCode StatusCode { get; set; }
		public string? ModeratorNote { get; set; }
		public DateTime CreatedAt { get; set; }
	}
}
