using PRN231_WebApp.DTOs.Enums;

namespace PRN231_WebApp.DTOs.Document
{
    public class DocumentFilterRequest
    {
        public string? Search { get; set; }
        public DocumentSort? Sort { get; set; } 
        public DocumentType? Type { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

    }
}
