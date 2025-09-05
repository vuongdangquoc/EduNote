using Microsoft.IdentityModel.Tokens;
using PRN231.Models;
using PRN231.Repositories.Interfaces;
using PRN231.Services.Interfaces;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace PRN231.Services.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly IRefreshTokenRepository _repo;
        private readonly IConfiguration _cfg;
        public AuthService(IRefreshTokenRepository repo, IConfiguration cfg)
        {
            _repo = repo; _cfg = cfg;
        }

        string GenJwt(AppUser u)
        {
            var claims = new[]
            {
            new Claim(JwtRegisteredClaimNames.Sub, u.Id.ToString()),
            new Claim(ClaimTypes.Name, u.Username),
            new Claim(ClaimTypes.Role, u.Role.ToString()),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };
            var key = new SymmetricSecurityKey(
                            Encoding.UTF8.GetBytes(_cfg["Jwt:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var jwt = new JwtSecurityToken(
                issuer: _cfg["Jwt:Issuer"],
                audience: _cfg["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(15),
                signingCredentials: creds);
            return new JwtSecurityTokenHandler().WriteToken(jwt);
        }

        public async Task<(string access, string refresh)> GenerateTokensAsync(AppUser user)
        {
            var access = GenJwt(user);
            var refresh = Guid.NewGuid().ToString("N") + Guid.NewGuid().ToString("N");
            await _repo.AddAsync(new RefreshToken
            {
                Id = Guid.NewGuid(),
                Token = refresh,
                UserId = user.Id,
                ExpiresAt = DateTime.UtcNow.AddDays(14)
            });
            await _repo.SaveChangesAsync();
            return (access, refresh);
        }

        public async Task<(string access, string refresh)?> RefreshAsync(string refreshToken)
        {
            var saved = await _repo.GetByTokenAsync(refreshToken);
            if (saved == null || saved.RevokedAt != null || saved.ExpiresAt < DateTime.UtcNow)
                return null;

            saved.RevokedAt = DateTime.UtcNow;
            var newRefresh = Guid.NewGuid().ToString("N") + Guid.NewGuid().ToString("N");
            await _repo.AddAsync(new RefreshToken
            {
                Id = Guid.NewGuid(),
                Token = newRefresh,
                UserId = saved.UserId,
                ExpiresAt = DateTime.UtcNow.AddDays(14)
            });
            await _repo.SaveChangesAsync();
            return (GenJwt(saved.User), newRefresh);
        }

        public async Task RevokeAsync(string refreshToken)
        {
            var saved = await _repo.GetByTokenAsync(refreshToken);
            if (saved is { RevokedAt: null })
            {
                saved.RevokedAt = DateTime.UtcNow;
                await _repo.SaveChangesAsync();
            }
        }
    }

}
