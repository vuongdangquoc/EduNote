using PRN231.Models;
using PRN231.Repositories.Interfaces;

namespace PRN231.Repositories.Implementations
{
    public class FlashcardRepository : GenericRepository<Flashcard>, IFlashcardRepository
    {
        public FlashcardRepository(AppDbContext context) : base(context)
        {
        }
    }
}
