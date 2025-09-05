using PRN231.Models.Enums;

namespace PRN231.DTOs.Question
{
    public class QuestionCreateDTO
    {
        public string QuestionText { get; set; }
        public QuestionType QuestionType { get; set; }
        public string? OptionA { get; set; }
        public string? OptionB { get; set; }
        public string? OptionC { get; set; }
        public string? OptionD { get; set; }
        public string? CorrectOption { get; set; }
        public string? Answer { get; set; }
    }
}
