using PRN231.DTOs.Comment;
using PRN231.Models;

namespace PRN231.Services.Interfaces
{
    public interface ICommentService : IGenericService<Comment>
    {
        Task<List<CommentDTO>> GetCommentsByDocumentIdAsync(Guid documentId);

        Task<bool> AddComment(Guid userID, CommentCreateDTO commentCreateDTO);
    }
}
