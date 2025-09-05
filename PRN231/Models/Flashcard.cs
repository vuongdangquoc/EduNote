using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PRN231.Models
{
    public class Flashcard
    {
        [Key]
        public Guid ID { get; set; } = Guid.NewGuid();

        public string? ImageUrl { get; set; }
        [Required]
        public Guid SetID { get; set; }

        [ForeignKey("SetID")]
        public virtual FlashcardSet FlashcardSet { get; set; }
        [Required]
        public string Term { get; set; }
        [Required]
        public string Definition { get; set; }
    }
}
