using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace PRN231.DTOs.Comment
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

    public static class CommentExtensions
    {
        public static CommentDTO ToResponseDTO(this Models.Comment document)
        {
            return new CommentDTO
            {
                ID = document.ID,
                DocumentID = document.DocumentID,
                UserName = document.User?.Username,
                Content = document.Content,
                ParentCommentID = document.ParentCommentID,
                CreateDate = document.CreatedAt != null ? DateOnly.FromDateTime(document.CreatedAt) : DateOnly.MinValue
            };
        }
    }
}
