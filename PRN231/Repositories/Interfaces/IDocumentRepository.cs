using PRN231.DTOs.Document;
using PRN231.Models;
using System.Linq.Expressions;

namespace PRN231.Repositories.Interfaces
{
    public interface IDocumentRepository : IGenericRepository<Document>
    {
        public IQueryable<Document> GetAllDocument();
        public Task<Document?> GetDocumentsByIdAsync(Guid id, params Expression<Func<Document, object>>[] includes);
        public IQueryable<Document> GetDocumentsByUserIdAsync(Guid userId);
        Task<bool> DeactivateAsync(Guid id);
		Task<List<SoldDocumentResponse>> GetSoldDocumentsByOwnerAsync(Guid ownerId, DocumentFilterRequest? filter);

	}
}
