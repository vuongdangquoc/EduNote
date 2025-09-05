namespace PRN231_WebApp.DTOs.Document
{
    public class DocumentListResponse
    {
        public List<DocumentResponseDTO> Items { get; set; } = new();
        public int TotalCount { get; set; }
    }
}
