using PRN231.DTOs.Flashcard;
using PRN231.Models;
using System.ComponentModel.DataAnnotations;

namespace PRN231.DTOs.FlashcardSet
{
    public class FlashcardSetCreateDto
    {
        [Required]
        [MaxLength(255)]
        public string Title { get; set; }

        public string? Description { get; set; }

        [Required]
        public bool IsPublic { get; set; }

        public ICollection<FlashcardCreateDto> Flashcards { get; set; } = new List<FlashcardCreateDto>();
    }
}
