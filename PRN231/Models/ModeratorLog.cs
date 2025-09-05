using PRN231.Models.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PRN231.Models
{
    public class ModeratorLog
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid ModeratorID { get; set; }
        [ForeignKey("ModeratorID")]
        public virtual AppUser Moderator { get; set; }

        public ActionLog ActionLog { get; set; }

        public TargetType TargetType { get; set; }

        public Guid TargetId { get; set; }

        public string? Description { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
