using Microsoft.EntityFrameworkCore;
using PRN231.Models;
using PRN231.Models.Enums;
using PRN231.Repositories.Interfaces;
using System.Linq.Expressions;

namespace PRN231.Repositories.Implementations
{
    public class AppUserRepository : GenericRepository<AppUser>, IAppUserRepository
    {
        private readonly AppDbContext _context;
        public AppUserRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<AppUser> GetUserByIdAsync(Guid id, params Expression<Func<AppUser, object>>[] includes)
        {
            if (id == Guid.Empty)
            {
                throw new ArgumentException("User ID cannot be empty.", nameof(id));
            }

            IQueryable<AppUser> query = _context.AppUsers;

            foreach (var include in includes)
            {
                query = query.Include(include);
            }

            return await query.FirstOrDefaultAsync(d => d.Id == id);
        }
        public async Task<AppUser?> GetByUsernameAsync(string username)
        {
            return await _context.AppUsers
                                 .FirstOrDefaultAsync(u => u.Username == username);
        }

        public async Task<AppUser> GetByUsernameOrEmailAsync(string username, string email)
        {
            return await _context.AppUsers
                .FirstOrDefaultAsync(u => u.Username == username || u.Email == email);
        }

        public async Task AddAsync(AppUser user)
        {
            await _context.AppUsers.AddAsync(user);
            await _context.SaveChangesAsync();
        }
        public async Task<AppUser?> GetByEmailAsync(string email)
        {
            return await _context.AppUsers.FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<AppUser> CreateAsync(AppUser user)
        {
            _context.AppUsers.Add(user);
            await _context.SaveChangesAsync();
            return user;
        }
        //
        public async Task<AppUser> GetByTokenAsync(string token)
        {
            return await _context.AppUsers.FirstOrDefaultAsync(u => u.EmailConfirmationToken == token);
        }

        public async Task UpdateAsync(AppUser user)
        {
            _context.AppUsers.Update(user);
            await _context.SaveChangesAsync();
        }
        // Quên mật khẩu
        public async Task<AppUser?> GetByResetTokenAsync(string token) =>
    await _context.AppUsers.FirstOrDefaultAsync(u => u.PasswordResetToken == token);
        public async Task<AppUser?> GetUserByEmailAsync(string email)
        {
            return await _context.AppUsers
                                 .FirstOrDefaultAsync(u => u.Email == email);
        }

        //
        public async Task<AppUser?> GetByIdAsync(Guid id) =>
    await _context.AppUsers.FirstOrDefaultAsync(u => u.Id == id);

        public async Task<List<AppUser>> GetAllAsync()
        {
            try
            {
                return await _context.AppUsers.ToListAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine("[AppUserRepository] ERROR: " + ex.Message);
                return [];
            }
        }

        public async Task<bool> UpdateStatusAsync(AppUser user)
        {
            try
            {
                _context.AppUsers.Update(user);
                await _context.SaveChangesAsync();

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("[AppUserRepository] ERROR: " + ex.Message);
                return false;
            }
        }
    
		public IQueryable<AppUser> GetAllModerators()
		{
			return _context.AppUsers
				.Where(u => u.Role == UserRole.Moderator)
				.AsQueryable();
		}

        public async Task<AppUser?> GetByReportAsync(Guid reportId)
        {
            var report = await _context.Reports.FirstOrDefaultAsync(r => r.Id == reportId);
            if (report != null)
            {
                var appUser = await _context.AppUsers.FirstOrDefaultAsync(u => u.Id == report.UserId);
                if (appUser != null)
                {
                    return appUser;
                }
            }

            return null;
        }
    }
}
