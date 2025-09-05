using PRN231.Models;
using PRN231.Repositories.Interfaces;
using PRN231.Services.Interfaces;

namespace PRN231.Services.Implementations
{
    public class WithdrawalHistoryService : GenericService<WithdrawalHistory>, IWithdrawalHistoryService
    {
        private readonly IWithdrawalHistoryRepository _withdrawalHistoryRepository;

        public WithdrawalHistoryService(IWithdrawalHistoryRepository repository) : base(repository)
        {
            _withdrawalHistoryRepository = repository;
        }

        public async Task AddAsync(WithdrawalHistory withdrawal)
        {
            await _withdrawalHistoryRepository.AddAsync(withdrawal);
        }
    }
}
