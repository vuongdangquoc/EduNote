using Microsoft.EntityFrameworkCore;
using PRN231.DTOs.Admin;
using PRN231.Models;
using PRN231.Models.Enums;
using PRN231.Repositories.Interfaces;

namespace PRN231.Repositories.Implementations
{
    public class RevenueShareRepository : GenericRepository<RevenueShare>, IRevenueShareRepository
    {
        private readonly AppDbContext _context;

        public RevenueShareRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<PaginatedResult<RevenueShare>> GetAllWithUserAndDocumentAsync(int page, int pageSize)
        {
            var query = _context.RevenueShares
                .Include(rs => rs.User)
                .Include(rs => rs.Document)
                .Where(x => x.StatusCode != StatusCode.Deleted)
                .OrderByDescending(rs => rs.CreatedAt);

            var totalItems = await query.CountAsync();
            var items = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PaginatedResult<RevenueShare>
            {
                Items = items,
                TotalCount = totalItems,
                Page = page,
                PageSize = pageSize
            };
        }

        public async Task<(List<RevenueShare>, int)> FilterRevenueSharesAsync(RevenueShareFilterDto filterDto)
        {
            var query = _context.RevenueShares
                .Include(x => x.User)
                .Include(x => x.Document)
                .Where(x => x.StatusCode != StatusCode.Deleted) 
                .AsQueryable();

            if (filterDto.FromDate.HasValue)
                query = query.Where(x => x.CreatedAt >= filterDto.FromDate.Value);

            if (filterDto.ToDate.HasValue)
                query = query.Where(x => x.CreatedAt <= filterDto.ToDate.Value);

            if (filterDto.StatusCode.HasValue)
                query = query.Where(x => x.StatusCode == filterDto.StatusCode.Value);

            int total = await query.CountAsync();

            var data = await query
                .OrderByDescending(x => x.CreatedAt)
                .Skip((filterDto.Page - 1) * filterDto.PageSize)
                .Take(filterDto.PageSize)
                .ToListAsync();

            return (data, total);
        }

        public async Task<RevenueShareStatisticDto> GetStatisticsAsync(RevenueShareFilterDto filterDto)
        {
            var query = _context.RevenueShares
                .Include(x => x.User)
                .AsQueryable();

            if (filterDto.FromDate.HasValue)
                query = query.Where(x => x.CreatedAt >= filterDto.FromDate.Value);

            if (filterDto.ToDate.HasValue)
                query = query.Where(x => x.CreatedAt <= filterDto.ToDate.Value);

            if (filterDto.StatusCode.HasValue)
                query = query.Where(x => (int)x.StatusCode == (int)filterDto.StatusCode.Value);

            var totalPaid = await query.Where(x => x.PaidAt != null && x.StatusCode == StatusCode.Approved).SumAsync(x => x.Amount);
            var totalUnpaid = await query.Where(x => x.PaidAt == null && x.StatusCode != StatusCode.Approved).SumAsync(x => x.Amount);

            var topSeller = await query
                .GroupBy(x => x.User.Username)
                .Select(g => new { Username = g.Key, Total = g.Sum(x => x.Amount) })
                .OrderByDescending(x => x.Total)
                .FirstOrDefaultAsync();

            return new RevenueShareStatisticDto
            {
                TotalPaidAmount = totalPaid,
                TotalUnpaidAmount = totalUnpaid,
                TopSellerUsername = topSeller?.Username ?? "N/A"
            };
        }

        public async Task<List<RevenueShare>> GetAllAsync()
        {
            return await _context.RevenueShares
                .Include(rs => rs.User)
                .Include(rs => rs.Document)
                .Where(rs => rs.StatusCode != StatusCode.Deleted && rs.StatusCode != StatusCode.Rejected)
                .ToListAsync();
        }
    }

}

