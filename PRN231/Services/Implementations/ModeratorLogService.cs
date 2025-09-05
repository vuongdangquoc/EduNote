using PRN231.Models;
using PRN231.Repositories.Interfaces;
using PRN231.Services.Interfaces;

namespace PRN231.Services.Implementations
{
    public class ModeratorLogService : GenericService<ModeratorLog>, IModeratorLogService
    {
        private readonly IModeratorLogRepository _moderatorLogRepository;
        public ModeratorLogService(IModeratorLogRepository repository) : base(repository)
        {
            _moderatorLogRepository = repository;
        }
    }
}
