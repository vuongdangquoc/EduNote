using PRN231.DTOs.FlashcardSet;
using PRN231.Models;
using PRN231.Repositories.Implementations;
using PRN231.Repositories.Interfaces;
using PRN231.Services.Interfaces;
using System.Linq.Expressions;

namespace PRN231.Services.Implementations
{
    public class FlashcardSetService : GenericService<FlashcardSet>, IFlashcardSetService
    {
        private readonly IFlashcardSetRepository _flashcardSetRepository;
        public FlashcardSetService(IFlashcardSetRepository repository) : base(repository)
        {
            _flashcardSetRepository = repository;
        }

        public async Task<bool> DeactivateAsync(Guid id)
        {
            return await _flashcardSetRepository.DeactivateAsync(id);
        }

        public async Task<(IEnumerable<FlashcardSet> Items, int TotalCount)> GetByPageWithUserAsync(IEnumerable<Expression<Func<FlashcardSet, bool>>>? filters = null, Expression<Func<FlashcardSet, object>>? orderBy = null, bool descending = false, string? search = null, Expression<Func<FlashcardSet, string>>? searchExpression = null, int pageNumber = 1, int pageSize = 10, CancellationToken cancellationToken = default)
        {
            return await _flashcardSetRepository.GetByPageWithUserAsync(filters, orderBy, descending, search, searchExpression, pageNumber, pageSize, cancellationToken);
        }

        public async Task<List<FlashcardSetPublicDto>> GetTopPublicFlashcardAsync()
        {
            var list = await _flashcardSetRepository.GetTopPublicFlashcardAsync();
            return list.Select(fs => new FlashcardSetPublicDto
            {
                Id = fs.ID,
                Username = fs.User.Username,
                Title = fs.Title,
                Description = fs.Description
            }).ToList();
        }
    }
}
