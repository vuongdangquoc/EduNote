namespace PRN231_WebApp.DTOs.Question
{
    public class QuestionDto
    {
        public Guid Id { get; set; }
        public string QuestionText { get; set; } = string.Empty;
        public QuestionType QuestionType { get; set; }

        // For type 1 (Multiple Choice)
        public string? OptionA { get; set; }
        public string? OptionB { get; set; }
        public string? OptionC { get; set; }
        public string? OptionD { get; set; }
        public string? CorrectOption { get; set; }

        // For type 2 (Short Answer)
        public string? Answer { get; set; }
    }
}
