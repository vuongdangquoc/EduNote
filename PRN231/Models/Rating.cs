using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace PRN231.Models
{
    public class Rating
    {

        [Required]
        public Guid DocumentID { get; set; }

        [ForeignKey("DocumentID")]
        public virtual Document Document { get; set; }

        [Required]
        public Guid UserID { get; set; }

        [ForeignKey("UserID")]
        public virtual AppUser User { get; set; }

        [Range(1, 5)]
        public int Star { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
