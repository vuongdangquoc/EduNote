using Microsoft.EntityFrameworkCore;
using PRN231.Models;
using PRN231.Repositories.Interfaces;

namespace PRN231.Repositories.Implementations
{
    public class WithdrawalHistoryRepository : GenericRepository<WithdrawalHistory>, IWithdrawalHistoryRepository
    {
        private readonly DbContext _context;

        public WithdrawalHistoryRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task AddAsync(WithdrawalHistory withdrawal)
        {
            await _context.Set<WithdrawalHistory>().AddAsync(withdrawal);
            await _context.SaveChangesAsync();
        }
    }
}
