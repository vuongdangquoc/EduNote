using PRN231.Models;

namespace PRN231.Repositories.Interfaces
{
    public interface IWithdrawalHistoryRepository : IGenericRepository<WithdrawalHistory>
    {
        Task AddAsync(WithdrawalHistory withdrawal);
    }
}
