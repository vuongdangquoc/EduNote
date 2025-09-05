using Microsoft.AspNetCore.Identity.Data;
using PRN231.DTOs.Admin;
using PRN231.DTOs.AppUser;
using PRN231.DTOs.Moderator;
using PRN231.DTOs.Register;
using PRN231.Models;

namespace PRN231.Services.Interfaces
{
    public interface IAppUserService : IGenericService<AppUser>
    {
        Task<AppUser?> LoginAsync(string username, string password);
        Task<AppUser> RegisterAsync(RegisterRequestDTO request);
        Task<AppUser> RegisterFromGoogleAsync(string name, string email);
        Task<AppUser?> GetUserByEmailAsync(string email);
        Task<AppUser?> GetByTokenAsync(string token);
        Task UpdateAsync(AppUser user);
        Task<AppUser?> GetByResetTokenAsync(string token);
        Task<bool> GeneratePasswordResetAsync(string email);  
        Task<bool> ResetPasswordAsync(string token, string newPwd);
        //
        Task<UserProfileDTO?> GetProfileAsync(Guid id);

        Task<UserInfoDTO> GetUserInfoAsync(Guid id);
        Task UpdateUserBankAccount(Guid userId, string bankAccount);

        Task<bool> CheckUserBuyDocument(Guid userId, Guid documentId);

        Task<bool> CheckIfUserRatedDocument(Guid userId, Guid documentId);
        Task<List<ManageUsersDTO>> GetAllUsersAsync();
        Task<bool> UpdateStatusAsync(UpdateStatusDTO dto);
        Task<ModeratorListResponse> GetFilterModeratorsAsync(ModeratorFilterRequest filter);
        Task<bool> IncreaseViolationCountAsync(Guid reportId);
        //
        Task<PaginatedResult<AppUserWithdrawalDTO>> GetUsersWithPendingRequestsAsync(int page, int pageSize);

        Task<bool> ApproveWithdrawalAsync(Guid userId, IWithdrawalHistoryService withdrawalHistoryService, INotificationService notificationService);
        Task<bool> ApproveWithdrawalsAsync(List<Guid> userIds, IWithdrawalHistoryService withdrawalHistoryService, INotificationService notificationService);
    }
}
