using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using PRN231.DTOs.Admin;
using PRN231.Models;
using PRN231.Models.Enums;
using PRN231.Repositories.Implementations;
using PRN231.Repositories.Interfaces;
using PRN231.Services.Interfaces;

namespace PRN231.Services.Implementations
{
    public class RevenueShareService : GenericService<RevenueShare>, IRevenueShareService
    {
        private readonly IRevenueShareRepository _repository;
        private readonly IAppUserRepository _appUserRepository;


        public RevenueShareService(IRevenueShareRepository repository , IAppUserRepository appUserRepository) : base(repository)
        {
            _repository = repository;
            _appUserRepository = appUserRepository;
        }

        public async Task<PaginatedResult<RevenueShareViewModel>> GetAllWithUserAndDocumentAsync(int page, int pageSize)
        {
            var result = await _repository.GetAllWithUserAndDocumentAsync(page, pageSize);

            var viewModel = result.Items.Select(r => new RevenueShareViewModel
            {
                Id = r.Id,
                DocumentTitle = r.Document?.Title ?? "N/A",
                Username = r.User?.Username ?? "N/A",
                Amount = r.Amount,
                StatusCode = (StatusCode)r.StatusCode, // Ép kiểu từ int sang enum nếu r.StatusCode là int
                CreatedAt = r.CreatedAt,
                PaidAt = r.PaidAt
            }).ToList();

            return new PaginatedResult<RevenueShareViewModel>
            {
                Items = viewModel,
                TotalCount = result.TotalCount,
                Page = page,
                PageSize = pageSize
            };
        }

        public async Task<(List<RevenueShareReportDto>, int)> FilterRevenueSharesAsync(RevenueShareFilterDto filterDto)
        {
            var (data, total) = await _repository.FilterRevenueSharesAsync(filterDto);

            var result = data.Select(r => new RevenueShareReportDto
            {
                Id = r.Id,
                Username = r.User?.Username ?? "N/A",
                DocumentTitle = r.Document?.Title ?? "N/A",
                Amount = r.Amount,
                StatusCode = r.StatusCode, 
                PaymentDate = r.PaidAt,
                CreatedAt = r.CreatedAt
            }).ToList();

            return (result, total);
        }

        public Task<RevenueShareStatisticDto> GetStatisticsAsync(RevenueShareFilterDto filterDto)
        {
            return _repository.GetStatisticsAsync(filterDto);
        }

        public async Task ProcessPendingRevenueSharesAsync()
        {
            var sevenDaysAgo = DateTime.Now.AddDays(-7); // Sử dụng DateTime.Now cho múi giờ +07
            var pendingShares = await _repository.GetAllAsync();

            foreach (var share in pendingShares)
            {
                if (share.UserId.HasValue)
                {
                    var user = await _appUserRepository.GetByIdAsync(share.UserId.Value);
                    if (user != null)
                    {
                        share.StatusCode = StatusCode.Approved;
                        share.PaidAt = DateTime.Now;
                        await _repository.UpdateAsync(share);

                        decimal amountToAdd = share.Amount * 0.7m;
                        user.WithdrawWallet += amountToAdd;
                        await _appUserRepository.UpdateAsync(user);
                    }
                    else
                    {
                        Console.WriteLine($"User with ID {share.UserId.Value} not found for RevenueShare ID: {share.Id}");
                    }
                }
                else
                {
                    Console.WriteLine($"RevenueShare ID: {share.Id} has no UserId");
                }
            }
        }

    }
}