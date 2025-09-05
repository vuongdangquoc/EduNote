using PRN231.Models.Enums;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace PRN231.Models
{
    public class FlashcardSet
    {
        [Key]
        public Guid ID { get; set; } = Guid.NewGuid();

        [Required]
        public Guid UserID { get; set; }

        // Điều hướng đến entity User (nếu có)
        [ForeignKey("UserID")]
        public virtual AppUser User { get; set; }

        [Required]
        [MaxLength(255)]
        public string Title { get; set; }

        public string? Description { get; set; }

        public bool IsPublic { get; set; } = false;

        [Required]
        public StatusCode Status { get; set; } = StatusCode.Approved;

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime? UpdatedAt { get; set; }

        public virtual ICollection<Flashcard> Flashcards { get; set; } = new List<Flashcard>();
        public virtual ICollection<Report> Reports { get; set; } = new List<Report>();
    }
}
