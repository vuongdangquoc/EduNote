namespace PRN231.DTOs.Document
{
	public class SoldDocumentResponse
	{
		public Guid DocumentId { get; set; }
		public string Title { get; set; }
		public decimal Price { get; set; }
		public int? TotalSold { get; set; }
	}
}
