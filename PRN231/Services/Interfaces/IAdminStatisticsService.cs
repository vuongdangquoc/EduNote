using PRN231.DTOs.Admin;
using PRN231.DTOs.Moderator;

namespace PRN231.Services.Interfaces
{
    public interface IAdminStatisticsService
    {
        Task<AdminStatisticDTO> GetStatisticsAsync(int? month, int? year, Guid? moderatorId = null, bool isSuperAdmin = false);
        Task<List<ModeratorDTO>> GetActiveModeratorsAsync();
        Task<List<ModeratorDTO>> GetAllModeratorsAsync();
        Task<ModeratorDTO?> GetModeratorByIdAsync(Guid id);
        Task<List<ModeratorActivityDto>> GetModeratorActivitiesAsync(int? month = null, int? year = null, Guid? moderatorId = null);
        Task<Dictionary<string, int>> GetModeratorActionSummaryAsync(int? month = null, int? year = null);
    }
}
