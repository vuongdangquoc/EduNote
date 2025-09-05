namespace PRN231.DTOs.Moderator
{
	public class ModeratorListResponse
	{
		public List<ModeratorResponseDTO> Items { get; set; } = new();
		public int TotalCount { get; set; }
	}
}
