namespace PRN231.DTOs.Premium
{
	public class PremiumListResponse
	{
		public List<PremiumResponseDTO> Items { get; set; } = new();
		public int TotalCount { get; set; }
	}
}
