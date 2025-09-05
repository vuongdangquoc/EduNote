using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using PRN231.Models.Enums;

namespace PRN231.Models
{
    public class DepositHistory
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid UserId { get; set; }
        public decimal Amount { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public StatusCode Status { get; set; } = StatusCode.Pending;
        public string RedirectUrl { get; set; } = string.Empty;

        [ForeignKey("UserId")]
        public virtual AppUser User { get; set; }
    }
}
