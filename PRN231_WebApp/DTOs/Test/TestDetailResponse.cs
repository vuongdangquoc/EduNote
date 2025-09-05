using PRN231_WebApp.DTOs.Question;

namespace PRN231_WebApp.DTOs.Test
{
    public class TestDetailResponse
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public Guid UserId { get; set; }
        public int DurationInSeconds { get; set; }
        public List<QuestionDto> Questions { get; set; } = new();
    }
}
