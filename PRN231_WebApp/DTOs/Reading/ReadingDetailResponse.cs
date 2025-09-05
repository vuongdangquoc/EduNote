using PRN231_WebApp.DTOs.Question;

namespace PRN231_WebApp.DTOs.Reading
{
    public class ReadingDetailResponse
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public string Description { get; set; } = string.Empty;
        public Guid UserId { get; set; }

        public List<QuestionDto> Questions { get; set; } = new();
    }
}
