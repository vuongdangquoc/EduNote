using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using PRN231.Models.Enums;

namespace PRN231.Models
{
    public class Question
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public string QuestionText { get; set; }

        [Required]
        public QuestionType QuestionType { get; set; } // SingleChoice = 1, FillInBlank = 2

        public string? OptionA { get; set; }
        public string? OptionB { get; set; }
        public string? OptionC { get; set; }
        public string? OptionD { get; set; }

        public string? CorrectOption { get; set; }
        public string? Answer { get; set; }

        // Nullable: chỉ 1 trong 2 sẽ có giá trị
        public Guid? ReadingId { get; set; }
        [ForeignKey("ReadingId")]
        public virtual Reading? Reading { get; set; }

        public Guid? TestId { get; set; }
        [ForeignKey("TestId")]
        public virtual Test? Test { get; set; }
    }

}
