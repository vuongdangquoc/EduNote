using Microsoft.EntityFrameworkCore;
using PRN231.DTOs.Document;
using PRN231.Models;
using PRN231.Repositories.Interfaces;
using System.Linq.Expressions;

namespace PRN231.Repositories.Implementations
{
    public class DocumentRepository : GenericRepository<Document>, IDocumentRepository
    {
        private readonly AppDbContext _context;
        public DocumentRepository(AppDbContext context) : base(context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context)); ;
        }

        public IQueryable<Document> GetAllDocument()
        {
            var result =  _context.Documents;
            return result;
        }

        public async Task<Document?> GetDocumentsByIdAsync(Guid id, params Expression<Func<Document, object>>[] includes)
        {
            if (id == Guid.Empty)
            {
                throw new ArgumentException("User ID cannot be empty.", nameof(id));
            }

            IQueryable<Document> query = _context.Documents;

            foreach (var include in includes)
            {
                query = query.Include(include);
            }

            return await query.FirstOrDefaultAsync(d => d.ID == id);
        }

        public IQueryable<Document> GetDocumentsByUserIdAsync(Guid userId)
        {
            if (userId == Guid.Empty)
            {
                throw new ArgumentException("User ID cannot be empty.", nameof(userId));
            }

            var result = _context.Documents;

            return result;
        }

        public async Task<bool> DeactivateAsync(Guid id)
        {
            try
            {
                var document = await _context.Documents.FirstOrDefaultAsync(d => d.ID == id);
                if (document != null)
                {
                    document.Status = Models.Enums.StatusCode.Deleted;
                    await _context.SaveChangesAsync();
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("[DocumentRepository] ERROR: " + ex.Message);
                return false;
            }
        }

		public async Task<List<SoldDocumentResponse>> GetSoldDocumentsByOwnerAsync(Guid ownerId, DocumentFilterRequest? filter)
		{
			var query = _dbSet
				.Where(d => d.UserID == ownerId)
				.Select(d => new SoldDocumentResponse
				{
					DocumentId = d.ID,
					Title = d.Title,
					Price = d.Price,
					TotalSold = d.Payment.Count(p => p.StatusCode == Models.Enums.StatusCode.Approved)
				})
				.Where(d => d.TotalSold > 0);

			// TODO: N?u có filter thì áp d?ng thêm
			return await query.ToListAsync();
		}

	}
}
