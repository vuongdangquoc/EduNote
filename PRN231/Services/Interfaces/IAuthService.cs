using PRN231.Models;

namespace PRN231.Services.Interfaces
{
    public interface IAuthService
    {
        Task<(string access, string refresh)> GenerateTokensAsync(AppUser user);
        Task<(string access, string refresh)?> RefreshAsync(string refreshToken);
        Task RevokeAsync(string refreshToken);
    }
}
