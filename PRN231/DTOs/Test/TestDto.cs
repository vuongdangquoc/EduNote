using PRN231.DTOs.Question;

namespace PRN231.DTOs.Test
{
    public class TestDto
    {
        public string Title { get; set; }
        public string? Description { get; set; }
        public int DurationTimeInSecond { get; set; }
        public bool IsPremium { get; set; }
        public List<QuestionCreateDTO> Questions { get; set; } = new List<QuestionCreateDTO>();

    }
}
