using PRN231.Models;
using PRN231.Repositories.Interfaces;
using PRN231.Services.Interfaces;

namespace PRN231.Services.Implementations
{
    public class LimitService : GenericService<Limit>, ILimitService
    {
        private readonly ILimitRepository _limitRepository;
        public LimitService(ILimitRepository repository) : base(repository)
        {
            _limitRepository = repository;
        }
        public async Task ResetLimitsMonthlyAsync()
        {
            await _limitRepository.ResetAllLimitsAsync();
        }
    }
}
