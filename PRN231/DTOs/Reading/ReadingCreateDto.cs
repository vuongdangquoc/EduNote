using PRN231.DTOs.Question;
using System.ComponentModel.DataAnnotations;

namespace PRN231.DTOs.Reading
{
    public class ReadingCreateDto
    {
        [Required]
        public string Title { get; set; }

        [Required]
        public string Content { get; set; }

        public string? ImageUrl { get; set; }
        public string? Description { get; set; }
        public bool IsPremium { get; set; }
        public List<QuestionCreateDTO> Questions { get; set; } = new List<QuestionCreateDTO>();
    }
}
