using PRN231.Models.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PRN231.Models
{
    public class Document
    {
        [Key]
        public Guid ID { get; set; } = Guid.NewGuid();

        [Required]
        public Guid UserID { get; set; }

        [ForeignKey("UserID")]
        public virtual AppUser User { get; set; }

        [Required]
        public string Title { get; set; }

        [Required]
        public string Description { get; set; }
        public string? FilePath { get; set; }
        public string? SnapshotPath { get; set; }

        [Required]
        public decimal Price { get; set; } = 0.0m;
        public int View { get;set; } = 0;

        [Required]
        public StatusCode Status { get; set; } = StatusCode.Approved;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; }

        public DocumentType Type { get; set; } = DocumentType.Free;

        public virtual ICollection<Report> Reports { get; set; } = new List<Report>();
        public virtual ICollection<Payment> Payment { get; set; } = new List<Payment>();
        public virtual ICollection<RevenueShare> RevenueShare { get; set;} = new List<RevenueShare>();
        public virtual ICollection<Rating> Ratings { get; set; } = new List<Rating>();
        public virtual ICollection<Comment> Comments { get; set; } = new List<Comment>();
        public virtual ICollection<Tag> Tags { get; set; } = new List<Tag>();

    }
}
