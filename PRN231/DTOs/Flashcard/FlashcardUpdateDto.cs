using System.ComponentModel.DataAnnotations;

namespace PRN231.DTOs.Flashcard
{
    public class FlashcardUpdateDto
    {
        [Required]
        public Guid Id { get; set; }
        [Required]
        public Guid SetID { get; set; }
        [Required]
        public string Term { get; set; }
        [Required]
        public string Definition { get; set; }
    }
}
