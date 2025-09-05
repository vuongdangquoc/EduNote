namespace PRN231.DTOs.Report
{
	public class SystemErrorListResponse
	{
		public List<SystemErrorResponseDTO> Items { get; set; } = new();
		public int TotalCount { get; set; }
	}
}
