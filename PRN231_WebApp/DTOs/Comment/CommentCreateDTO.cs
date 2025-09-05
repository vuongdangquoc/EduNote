using System.ComponentModel.DataAnnotations;

namespace PRN231_WebApp.DTOs.Comment
{
    public class CommentCreateDTO
    {
        [Required]
        public Guid DocumentID { get; set; }


        [Required]
        public string? Content { get; set; }

        public Guid? ParentCommentID { get; set; }

    }
}
