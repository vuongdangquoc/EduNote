using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace PRN231.Models
{
    public class Comment
    {
        [Key]
        public Guid ID { get; set; } = Guid.NewGuid();

        [Required]
        public Guid DocumentID { get; set; }

        [ForeignKey("DocumentID")]
        public virtual Document Document { get; set; }

        [Required]
        public Guid UserID { get; set; }

        [ForeignKey("UserID")]
        public virtual AppUser User { get; set; }

        [Required]
        [MaxLength(1000)]
        public string Content { get; set; }

        public Guid? ParentCommentID { get; set; }

        [ForeignKey("ParentCommentID")]
        public virtual Comment? ParentComment { get; set; }

        public virtual ICollection<Comment> Replies { get; set; } = new List<Comment>();

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
