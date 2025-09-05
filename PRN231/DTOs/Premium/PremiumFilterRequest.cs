namespace PRN231.DTOs.Premium
{
	public class PremiumFilterRequest
	{
		public string? Search { get; set; }   // tìm theo Name / Description
		public int Page { get; set; } = 1;
		public int PageSize { get; set; } = 10;
	}
}
