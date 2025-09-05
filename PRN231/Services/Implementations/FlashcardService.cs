using PRN231.Models;
using PRN231.Repositories.Implementations;
using PRN231.Repositories.Interfaces;
using PRN231.Services.Interfaces;

namespace PRN231.Services.Implementations
{
    public class FlashcardService : GenericService<Flashcard>, IFlashcardService
    {
        private readonly IFlashcardRepository _flashcardRepository;
        public FlashcardService(IFlashcardRepository repository) : base(repository)
        {
            _flashcardRepository = repository;
        }
    }
}
