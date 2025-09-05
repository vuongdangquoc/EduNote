using PRN231.Models;
using System.Linq.Expressions;

namespace PRN231.Repositories.Interfaces
{
    public interface IAppUserRepository : IGenericRepository<AppUser>
    {
        Task<AppUser> GetUserByIdAsync(Guid id, params Expression<Func<AppUser, object>>[] includes);
        Task<AppUser?> GetByUsernameAsync(string username);
        Task<AppUser> GetByUsernameOrEmailAsync(string username, string email);
        Task AddAsync(AppUser user);
        Task<AppUser?> GetByEmailAsync(string email);
        Task<AppUser> CreateAsync(AppUser user);
        Task<AppUser> GetByTokenAsync(string token);
        Task UpdateAsync(AppUser user);
        Task<AppUser?> GetByResetTokenAsync(string token);
        Task<AppUser?> GetUserByEmailAsync(string email);
        Task<AppUser?> GetByIdAsync(Guid id);
        Task<List<AppUser>> GetAllAsync();
        Task<bool> UpdateStatusAsync(AppUser user);
		IQueryable<AppUser> GetAllModerators();

        Task<AppUser?> GetByReportAsync(Guid reportId);
    }
}
