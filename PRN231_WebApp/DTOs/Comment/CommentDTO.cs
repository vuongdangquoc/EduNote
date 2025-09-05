using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace PRN231_WebApp.DTOs.Comment
{
    public class CommentDTO
    {
        public Guid ID { get; set; } = Guid.NewGuid();

        public Guid DocumentID { get; set; }

        public string UserName { get; set; }

        public string? Content { get; set; }

        public Guid? ParentCommentID { get; set; }

        public DateOnly CreateDate { get; set; }
    }

}
