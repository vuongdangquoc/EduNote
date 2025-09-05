using Microsoft.EntityFrameworkCore;
using PRN231.DTOs.Admin;
using PRN231.DTOs.Moderator;
using PRN231.Models;
using PRN231.Models.Enums;
using PRN231.Services.Interfaces;

namespace PRN231.Services.Implementations
{
    public class AdminStatisticsService : IAdminStatisticsService
    {
        private readonly AppDbContext _db;

        public AdminStatisticsService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<AdminStatisticDTO> GetStatisticsAsync(
        int? month, int? year, Guid? moderatorId = null, bool isSuperAdmin = false)
        {
            var now = DateTime.UtcNow;
            int selMonth = month ?? now.Month;
            int selYear = year ?? now.Year;
            var from = new DateTime(selYear, selMonth, 1);
            var to = from.AddMonths(1);

            // Tổng user
            int totalUsers = await _db.AppUsers.CountAsync();

            // Tổng user còn premium: kiểm tra PremiumExpiryDate >= hiện tại
            int totalPremiumUsers = await _db.AppUsers
                .CountAsync(u => u.PremiumExpiryDate != null && u.PremiumExpiryDate >= now);
            int totalFreeUsers = totalUsers - totalPremiumUsers;

            // Doanh thu bán Premium trong tháng
            decimal totalPremiumRevenue = await _db.Payments
                .Where(x =>
                    x.PaymentType == PaymentType.Premium &&
                    x.StatusCode == StatusCode.Approved &&
                    x.CreatedAt >= from && x.CreatedAt < to)
                .SumAsync(x => x.PaymentAmount ?? 0);

            // Doanh thu bán Document trong tháng
            decimal totalDocumentRevenue = await _db.Payments
                .Where(x =>
                    x.PaymentType == PaymentType.Document &&
                    x.StatusCode == StatusCode.Approved &&
                    x.CreatedAt >= from && x.CreatedAt < to)
                .SumAsync(x => x.PaymentAmount ?? 0);

            // Tổng báo cáo nội dung trong tháng
            int totalReports = await _db.Reports
                .Where(r =>
                    r.ReportType == ReportType.Content &&
                    r.CreatedAt >= from && r.CreatedAt < to)
                .CountAsync();

            // Số bộ thẻ bị gỡ trong tháng
            int totalRemovedSets = await _db.FlashcardSets
                .Where(s =>
                    s.Status == StatusCode.Deleted &&
                    s.UpdatedAt != null &&
                    s.UpdatedAt >= from && s.UpdatedAt < to)
                .CountAsync();

            // Số document bị gỡ trong tháng
            int totalRemovedDocuments = await _db.Documents
                .Where(d =>
                    d.Status == StatusCode.Deleted &&
                    d.UpdatedAt != null &&
                    d.UpdatedAt >= from && d.UpdatedAt < to)
                .CountAsync();

            // Số tài khoản bị khóa (inactive)
            int totalLockedUsers = await _db.AppUsers
                .Where(u => !u.IsActive && u.UpdatedAt != null && u.UpdatedAt >= from && u.UpdatedAt < to)
                .CountAsync();

            // Hệ thống không tracking user bị xóa thực sự => để 0
            int totalDeletedUsers = 0;

            // Chuẩn bị object thống kê trả về
            var dto = new AdminStatisticDTO
            {
                TotalUsers = totalUsers,
                TotalFreeUsers = totalFreeUsers,
                TotalPremiumUsers = totalPremiumUsers,
                TotalPremiumRevenue = totalPremiumRevenue,
                TotalDocumentRevenue = totalDocumentRevenue,
                TotalReports = totalReports,
                TotalRemovedSets = totalRemovedSets,
                TotalRemovedDocuments = totalRemovedDocuments,
                TotalLockedUsers = totalLockedUsers,
                TotalDeletedUsers = totalDeletedUsers
            };

            if (isSuperAdmin)
            {
                // Lấy tất cả moderatorId trong logs cần thống kê
                var modIds = await _db.ModeratorLogs
                    .Where(x =>
                        x.CreatedAt >= from && x.CreatedAt < to &&
                        (moderatorId == null || x.ModeratorID == moderatorId))
                    .Select(x => x.ModeratorID)
                    .Distinct()
                    .ToListAsync();

                // Lấy mapping ModeratorId - Username từ AppUsers
                var modUsernames = await _db.AppUsers
                    .Where(u => modIds.Contains(u.Id))
                    .Select(u => new { u.Id, u.Username })
                    .ToListAsync();

                // Lấy thống kê từng action theo nhóm
                var modActionsRaw = await _db.ModeratorLogs
                    .Where(x =>
                        x.CreatedAt >= from && x.CreatedAt < to &&
                        (moderatorId == null || x.ModeratorID == moderatorId))
                    .GroupBy(x => x.ModeratorID)
                    .Select(g => new
                    {
                        ModeratorId = g.Key,
                        RemoveDocument = g.Count(x => x.ActionLog == ActionLog.RemoveDocument),
                        RemoveSet = g.Count(x => x.ActionLog == ActionLog.RemoveSet),
                        LockUser = g.Count(x => x.ActionLog == ActionLog.LockUser),
                        DeleteUser = g.Count(x => x.ActionLog == ActionLog.DeleteUser)
                    })
                    .ToListAsync();

                // Gắn tên moderator
                var modActions = modActionsRaw
                    .Select(m => new ModActionDto
                    {
                        ModeratorId = m.ModeratorId,
                        ModeratorName = modUsernames.FirstOrDefault(u => u.Id == m.ModeratorId)?.Username ?? "",
                        RemoveDocument = m.RemoveDocument,
                        RemoveSet = m.RemoveSet,
                        LockUser = m.LockUser,
                        DeleteUser = m.DeleteUser
                    })
                    .ToList();

                dto.ModeratorActions = modActions;
            }

            return dto;
        }
        /// <summary>
        /// Lấy danh sách moderator active để populate dropdown
        /// </summary>
        public async Task<List<ModeratorDTO>> GetActiveModeratorsAsync()
        {
            return await _db.AppUsers
                .Where(u => u.Role == UserRole.Moderator && u.IsActive)
                .Select(u => new ModeratorDTO
                {
                    Id = u.Id,
                    Username = u.Username,
                    Email = u.Email,
                    IsActive = u.IsActive,
                    CreatedAt = u.CreatedAt
                })
                .OrderBy(u => u.Username)
                .ToListAsync();
        }

        /// <summary>
        /// Lấy tất cả moderator (bao gồm inactive) - cho Super Admin
        /// </summary>
        public async Task<List<ModeratorDTO>> GetAllModeratorsAsync()
        {
            return await _db.AppUsers
                .Where(u => u.Role == UserRole.Moderator)
                .Select(u => new ModeratorDTO
                {
                    Id = u.Id,
                    Username = u.Username,
                    Email = u.Email,
                    IsActive = u.IsActive,
                    CreatedAt = u.CreatedAt
                })
                .OrderBy(u => u.Username)
                .ToListAsync();
        }

        /// <summary>
        /// Lấy thông tin moderator theo ID
        /// </summary>
        public async Task<ModeratorDTO?> GetModeratorByIdAsync(Guid id)
        {
            return await _db.AppUsers
                .Where(u => u.Id == id && u.Role == UserRole.Moderator)
                .Select(u => new ModeratorDTO
                {
                    Id = u.Id,
                    Username = u.Username,
                    Email = u.Email,
                    IsActive = u.IsActive,
                    CreatedAt = u.CreatedAt
                })
                .FirstOrDefaultAsync();
        }

        /// <summary>
        /// Lấy thống kê hoạt động của moderator trong khoảng thời gian
        /// </summary>
        public async Task<List<ModeratorActivityDto>> GetModeratorActivitiesAsync(
            int? month = null, int? year = null, Guid? moderatorId = null)
        {
            var now = DateTime.UtcNow;
            int selMonth = month ?? now.Month;
            int selYear = year ?? now.Year;
            var from = new DateTime(selYear, selMonth, 1);
            var to = from.AddMonths(1);

            var activities = await _db.ModeratorLogs
                .Where(x => x.CreatedAt >= from && x.CreatedAt < to &&
                           (moderatorId == null || x.ModeratorID == moderatorId))
                .GroupBy(x => x.ModeratorID)
                .Select(g => new ModeratorActivityDto
                {
                    ModeratorId = g.Key,
                    ModeratorName = _db.AppUsers.Where(u => u.Id == g.Key).Select(u => u.Username).FirstOrDefault(),
                    TotalActions = g.Count(),
                    RemoveDocument = g.Count(x => x.ActionLog == ActionLog.RemoveDocument),
                    RemoveSet = g.Count(x => x.ActionLog == ActionLog.RemoveSet),
                    LockUser = g.Count(x => x.ActionLog == ActionLog.LockUser),
                    DeleteUser = g.Count(x => x.ActionLog == ActionLog.DeleteUser),
                    ApproveDocument = g.Count(x => x.ActionLog == ActionLog.ApproveDocument),
                    ApproveSet = g.Count(x => x.ActionLog == ActionLog.ApproveSet),
                    RejectDocument = g.Count(x => x.ActionLog == ActionLog.RejectDocument),
                    RejectSet = g.Count(x => x.ActionLog == ActionLog.RejectSet),
                    MarkReportInvalid = g.Count(x => x.ActionLog == ActionLog.MarkReportInvalid)
                })
                .ToListAsync();

            return activities;
        }

        /// <summary>
        /// Lấy tổng số hoạt động của tất cả moderator theo từng loại action
        /// </summary>
        public async Task<Dictionary<string, int>> GetModeratorActionSummaryAsync(
            int? month = null, int? year = null)
        {
            var now = DateTime.UtcNow;
            int selMonth = month ?? now.Month;
            int selYear = year ?? now.Year;
            var from = new DateTime(selYear, selMonth, 1);
            var to = from.AddMonths(1);

            var actionCounts = await _db.ModeratorLogs
                .Where(x => x.CreatedAt >= from && x.CreatedAt < to)
                .GroupBy(x => x.ActionLog)
                .Select(g => new { Action = g.Key.ToString(), Count = g.Count() })
                .ToDictionaryAsync(x => x.Action, x => x.Count);

            return actionCounts;
        }
    }
}
