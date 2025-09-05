using PRN231.DTOs.Flashcard;
using System.ComponentModel.DataAnnotations;

namespace PRN231.DTOs.FlashcardSet
{
    public class FlashcardSetUpdateDto
    {
        [Required]
        public Guid Id { get; set; }
        [Required]
        [MaxLength(255)]
        public string Title { get; set; }

        public string? Description { get; set; }

        [Required]
        public bool IsPublic { get; set; }

        public ICollection<FlashcardUpdateDto> Flashcards { get; set; } = new List<FlashcardUpdateDto>();
    }
}
