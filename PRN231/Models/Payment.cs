using PRN231.Models.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PRN231.Models
{
    public class Payment
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid UserId { get; set; }
        [ForeignKey("UserId")]
        public virtual AppUser User { get; set; }

        public Guid? DocumentId { get; set; }
        [ForeignKey("DocumentId")]
        public virtual Document? Document { get; set; }

        public Guid? PremiumId { get; set; }
        [ForeignKey("PremiumId")]
        public virtual Premium? Premium { get; set; }

        public decimal? PaymentAmount { get; set; }

        public PaymentType PaymentType { get; set; }

        public StatusCode StatusCode { get; set; } = StatusCode.Pending;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public string RedirectUrl { get; set; } = string.Empty;
    }
}
