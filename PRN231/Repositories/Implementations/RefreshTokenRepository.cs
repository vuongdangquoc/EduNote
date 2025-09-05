using Microsoft.EntityFrameworkCore;
using PRN231.Models;
using PRN231.Repositories.Interfaces;

namespace PRN231.Repositories.Implementations
{
    public class RefreshTokenRepository : IRefreshTokenRepository
    {
        private readonly AppDbContext _ctx;
        public RefreshTokenRepository(AppDbContext ctx) => _ctx = ctx;

        public Task AddAsync(RefreshToken token)
        {
            _ctx.RefreshTokens.Add(token);
            return Task.CompletedTask;
        }

        public Task<RefreshToken?> GetByTokenAsync(string token) =>
            _ctx.RefreshTokens.Include(r => r.User)
                              .FirstOrDefaultAsync(r => r.Token == token);

        public Task SaveChangesAsync() => _ctx.SaveChangesAsync();
    }

}
