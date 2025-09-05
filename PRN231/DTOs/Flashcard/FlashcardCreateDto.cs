using System.ComponentModel.DataAnnotations;

namespace PRN231.DTOs.Flashcard
{
    public class FlashcardCreateDto
    {

        [Required]
        public string Term { get; set; }
        [Required]
        public string Definition { get; set; }
    }
}
