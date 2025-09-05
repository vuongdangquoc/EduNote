using PRN231.Models;
using System.Linq.Expressions;

namespace PRN231.Repositories.Interfaces
{
    public interface IFlashcardSetRepository : IGenericRepository<FlashcardSet>
    {
        Task<(IEnumerable<FlashcardSet> Items, int TotalCount)> GetByPageWithUserAsync(
            IEnumerable<Expression<Func<FlashcardSet, bool>>>? filters = null,
            Expression<Func<FlashcardSet, object>>? orderBy = null,
            bool descending = false,
            string? search = null,
            Expression<Func<FlashcardSet, string>>? searchExpression = null,
            int pageNumber = 1,
            int pageSize = 10,
            CancellationToken cancellationToken = default);

        Task<bool> DeactivateAsync(Guid id);
        Task<List<FlashcardSet>> GetTopPublicFlashcardAsync();
    }
}
