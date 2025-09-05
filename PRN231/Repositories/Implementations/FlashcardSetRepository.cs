using Microsoft.EntityFrameworkCore;
using PRN231.Models;
using PRN231.Repositories.Interfaces;
using System.Linq.Expressions;

namespace PRN231.Repositories.Implementations
{
    public class FlashcardSetRepository : GenericRepository<FlashcardSet>, IFlashcardSetRepository
    {
        public FlashcardSetRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<(IEnumerable<FlashcardSet> Items, int TotalCount)> GetByPageWithUserAsync(
        IEnumerable<Expression<Func<FlashcardSet, bool>>>? filters = null,
        Expression<Func<FlashcardSet, object>>? orderBy = null,
        bool descending = false,
        string? search = null,
        Expression<Func<FlashcardSet, string>>? searchExpression = null,
        int pageNumber = 1,
        int pageSize = 10,
        CancellationToken cancellationToken = default)
        {
            // Bắt đầu từ FlashcardSets
            var baseQuery = _context.FlashcardSets
                .AsNoTracking()
                .Include(fs => fs.User);

            // Đặt lại query (vẫn là IQueryable<FlashcardSet>)
            IQueryable<FlashcardSet> query = baseQuery;

            // Sau đó apply filter
            if (filters != null && filters.Any())
            {
                foreach (var filter in filters)
                {
                    query = query.Where(filter);
                }
            }


            // Apply search
            if (!string.IsNullOrWhiteSpace(search) && searchExpression != null)
            {
                var toLowerMethod = typeof(string).GetMethod("ToLower", Type.EmptyTypes);
                var propertyToLower = Expression.Call(searchExpression.Body, toLowerMethod!);
                var constant = Expression.Constant(search.ToLower(), typeof(string));
                var containsMethod = typeof(string).GetMethod("Contains", new[] { typeof(string) });
                var containsExpression = Expression.Call(propertyToLower, containsMethod!, constant);
                var lambda = Expression.Lambda<Func<FlashcardSet, bool>>(containsExpression, searchExpression.Parameters[0]);
                query = query.Where(lambda);
            }

            // Apply order
            if (orderBy != null)
            {
                query = descending
                    ? query.OrderByDescending(orderBy)
                    : query.OrderBy(orderBy);
            }

            // Paging
            int totalCount = await query.CountAsync(cancellationToken);
            var items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return (items, totalCount);
        }

        public async Task<bool> DeactivateAsync(Guid id)
        {
            try
            {
                var flashcard = await _context.FlashcardSets.FirstOrDefaultAsync(d => d.ID == id);
                if (flashcard != null)
                {
                    flashcard.Status = Models.Enums.StatusCode.Deleted;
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
                Console.WriteLine("[FlashcardSetRepository] ERROR: " + ex.Message);
                return false;
            }
        }

        public async Task<List<FlashcardSet>> GetTopPublicFlashcardAsync()
        {
            try
            {
                var list = await _context.FlashcardSets.Include(fs => fs.User).Where(fs => fs.IsPublic).Take(4).ToListAsync();
                return list;
            }
            catch (Exception ex)
            {
                Console.WriteLine("[FlashcardSetRepository] ERROR: " + ex.Message);
                return [];
            }
        }
    }
}
