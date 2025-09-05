using PRN231.Models.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PRN231.Models
{
    public class Report
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid UserId { get; set; }
        [ForeignKey("UserId")]
        public virtual AppUser User { get; set; }

        public Guid? DocumentId { get; set; }
        [ForeignKey("DocumentId")]
        public virtual Document? Document { get; set; }

        public Guid? FlashcardSetId { get; set; }
        [ForeignKey("FlashcardSetId")]
        public virtual FlashcardSet? FlashcardSet { get; set; }

        public ReportType ReportType { get; set; }
        public string Description { get; set; }
        public StatusCode StatusCode { get; set; } = StatusCode.Pending;
        public Guid? ModeratorID { get; set; }
        [ForeignKey("ModeratorID")]
        public virtual AppUser? Moderator { get; set; }

        public string? ModeratorNote { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }
}
