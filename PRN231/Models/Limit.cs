using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PRN231.Models
{
    public class Limit
    {
        [Key]
        [ForeignKey("User")]
        public Guid UserId { get; set; }

        public int FlashcardSetCount { get; set; } = 0;
        public int FlashcardCount { get; set; } = 0;
        public int DocumentCount { get; set; } = 0;
        public decimal StorageUsed { get; set; } = 0m; // MB

        public int MaxFlashcardSets { get; set; }
        public int MaxFlashcards { get; set; }
        public int MaxDocuments { get; set; }
        public decimal MaxStorageMB { get; set; }

        public DateTime LastResetDate { get; set; } = DateTime.UtcNow;

        public virtual AppUser User { get; set; }
    }
}
