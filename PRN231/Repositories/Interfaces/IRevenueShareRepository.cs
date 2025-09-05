using PRN231.DTOs.Admin;
using PRN231.Models;

namespace PRN231.Repositories.Interfaces
{
    public interface IRevenueShareRepository : IGenericRepository<RevenueShare>
    {
        Task<PaginatedResult<RevenueShare>> GetAllWithUserAndDocumentAsync(int page, int pageSize);

        Task<(List<RevenueShare>, int)> FilterRevenueSharesAsync(RevenueShareFilterDto filterDto);
        Task<RevenueShareStatisticDto> GetStatisticsAsync(RevenueShareFilterDto filterDto);

        Task<List<RevenueShare>> GetAllAsync();
    }
}
