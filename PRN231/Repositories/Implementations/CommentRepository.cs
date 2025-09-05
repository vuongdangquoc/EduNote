using PRN231.Models;

namespace PRN231.Repositories.Implementations
{
    public class CommentRepository : GenericRepository<Models.Comment>, Interfaces.ICommentRepository
    {
        public CommentRepository(AppDbContext context) : base(context)
        {
        }

        public IQueryable<Comment> GetCommentsByDocumentIdAsync(Guid documentId)
        {
            var result = _context.Comments;

            return result;
        }
    }
}
