using PRN231.Models;
using System.Linq.Expressions;

namespace PRN231.Repositories.Interfaces
{
    public interface ICommentRepository : IGenericRepository<Comment>
    {
        IQueryable<Comment> GetCommentsByDocumentIdAsync(Guid documentId);
    }
}
