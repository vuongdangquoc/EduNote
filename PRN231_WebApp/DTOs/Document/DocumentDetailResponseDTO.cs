using PRN231_WebApp.DTOs.Comment;
using PRN231_WebApp.DTOs.Enums;

namespace PRN231_WebApp.DTOs.Document
{
    public class DocumentDetailResponseDTO
    {
        public Guid ID { get; set; }
        public Guid UserId { get; set; }
        public string? UserName { get; set; }

        public string? Title { get; set; }

        public string? Description { get; set; }

        public string? FilePath { get; set; }

        public decimal Price { get; set; }

        public StatusCode Status { get; set; }

        public int View { get; set; }

        public double Rating { get; set; }

        public int CountRating { get; set; }
        public DocumentType Type { get; set; }
        public List<string> Tags { get; set; } = new List<string>();
        public List<CommentDTO> Comments { get; set; } = new List<CommentDTO>();
        public DateOnly CreatedDate { get; set; }
    }
}