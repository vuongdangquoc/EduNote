using PRN231.Models;

namespace PRN231.Services.Interfaces
{
    public interface IWithdrawalHistoryService : IGenericService<WithdrawalHistory>
    {
        Task AddAsync(WithdrawalHistory withdrawal);
    }
}
