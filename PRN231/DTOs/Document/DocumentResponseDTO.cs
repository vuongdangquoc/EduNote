using PRN231.DTOs.Comment;
using PRN231.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace PRN231.DTOs.Document
{
    public class DocumentResponseDTO
    {
        public Guid ID { get; set; }

        public string? UserName { get; set; }

        public string? UserEmail { get; set; }

        public string? Title { get; set; }

        public string? Description { get; set; }

        public decimal Price { get; set; }

        public string FilePath { get; set; }
        public StatusCode Status { get; set; }

        public int View { get; set; }

        public double Rating { get; set; }

        public int CountRating { get; set; }
        public DateTime CreatedAt { get; set; }
        public DocumentType Type { get; set; }
        public List<string> Tags { get; set; } = new List<string>();
		public int? TotalSold { get; set; }

	}

	public static class DocumentExtensions
    {
        public static DocumentResponseDTO ToResponseDTO(this Models.Document document)
        {
            return new DocumentResponseDTO
            {
                ID = document.ID,
                UserName = document.User?.Username,
                UserEmail = document.User?.Email,
                Title = document.Title,
                Description = document.Description,
                Price = document.Price,
                FilePath = document.FilePath,
                Status = document.Status,
                View = document.View,
                Type = document.Type,
                Rating = document.Ratings.Any() ? document.Ratings.Average(r => r.Star) : 0,
                CountRating = document.Ratings.Count(),
                Tags = document.Tags.Select(t => t.Name).ToList(),
                CreatedAt  = document.CreatedAt
			};
        }
        public static DocumentDetailResponseDTO ToResponseDetailDTO(this Models.Document document)
        {
            return new DocumentDetailResponseDTO
            {
                ID = document.ID,
                UserId = document.UserID,
                UserName = document.User?.Username,
                Title = document.Title,
                Description = document.Description,
                FilePath = document.FilePath,
                Price = document.Price,
                Status = document.Status,
                View = document.View,
                Type = document.Type,
                Rating = document.Ratings.Any() ? document.Ratings.Average(r => r.Star) : 0,
                CountRating = document.Ratings.Count(),
                Tags = document.Tags.Select(t => t.Name).ToList(),
                CreatedDate = DateOnly.FromDateTime(document.CreatedAt),
                Comments  = document.Comments.Select(x => x.ToResponseDTO()).ToList(),
            };
        }
	}
}
