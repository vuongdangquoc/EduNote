using PRN231.DTOs.Admin;
using PRN231.Models;

namespace PRN231.Services.Interfaces
{
    public interface IRevenueShareService : IGenericService<RevenueShare>
    {
        Task<PaginatedResult<RevenueShareViewModel>> GetAllWithUserAndDocumentAsync(int page, int pageSize);

        Task<(List<RevenueShareReportDto>, int)> FilterRevenueSharesAsync(RevenueShareFilterDto filterDto);
        Task<RevenueShareStatisticDto> GetStatisticsAsync(RevenueShareFilterDto filterDto);
        Task ProcessPendingRevenueSharesAsync();
    }
}
