using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PRN231_WebApp.DTOs.Admin;
using PRN231_WebApp.DTOs.Enums;
using System.Security.Claims;
using System.Text.Json;

namespace PRN231_WebApp.Pages.Admin.ManageRevenueShare
{
    [Authorize]
    public class IndexModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;

        public IndexModel(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        [BindProperty]
        public RevenueShareFilterDtoWa Filter { get; set; } = new RevenueShareFilterDtoWa();
        public PaginatedResultWa<RevenueShareViewModel> Report { get; set; } = new();
        public RevenueShareStatisticDtoWa Statistics { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int page = 1, int pageSize = 10, DateTime? fromDate = null, DateTime? toDate = null, PRN231_WebApp.DTOs.Enums.StatusCode? statusCode = null)
        {
            var userRole = User.FindFirst(ClaimTypes.Role)?.Value;
            if (userRole != "3") 
            {
                TempData["Error"] = "Bạn không có quyền truy cập trang này.";
                return RedirectToPage("/Error");
            }

            Filter = new RevenueShareFilterDtoWa
            {
                Page = page,
                PageSize = pageSize,
                FromDate = fromDate,
                ToDate = toDate,
                StatusCode = statusCode
            };

            await LoadDataAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Dữ liệu lọc không hợp lệ";
                await LoadDataAsync();
                return Page();
            }

            await LoadDataAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostExportExcelAsync()
        {
            var client = _httpClientFactory.CreateClient();
            var baseUrl = _configuration["ApiSettings:BaseUrl"];

            var response = await client.PostAsJsonAsync($"{baseUrl}/api/RevenueShare/export-excel", Filter);
            if (!response.IsSuccessStatusCode)
            {
                TempData["Error"] = "Không thể xuất file Excel";
                await LoadDataAsync();
                return Page();
            }

            var stream = await response.Content.ReadAsStreamAsync();
            string excelName = $"RevenueShare_{DateTime.Now:yyyyMMddHHmmss}.xlsx";
            return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", excelName);
        }

        public async Task<IActionResult> OnPostApproveAsync(Guid id)
        {
            await UpdateStatusAsync(id, PRN231_WebApp.DTOs.Enums.StatusCode.Approved, DateTime.Now);
            return RedirectToPage("/Admin/ManageRevenueShare/Index", new
            {
                page = Filter.Page > 0 ? Filter.Page : 1,
                pageSize = Filter.PageSize > 0 ? Filter.PageSize : 10,
                fromDate = Filter.FromDate?.ToString("yyyy-MM-dd"),
                toDate = Filter.ToDate?.ToString("yyyy-MM-dd"),
                statusCode = Filter.StatusCode.HasValue ? (int?)Filter.StatusCode : null
            });
        }

        public async Task<IActionResult> OnPostRejectAsync(Guid id)
        {
            await UpdateStatusAsync(id, PRN231_WebApp.DTOs.Enums.StatusCode.Rejected, null);
            return RedirectToPage("/Admin/ManageRevenueShare/Index", new
            {
                page = Filter.Page > 0 ? Filter.Page : 1,
                pageSize = Filter.PageSize > 0 ? Filter.PageSize : 10,
                fromDate = Filter.FromDate?.ToString("yyyy-MM-dd"),
                toDate = Filter.ToDate?.ToString("yyyy-MM-dd"),
                statusCode = Filter.StatusCode.HasValue ? (int?)Filter.StatusCode : null
            });
        }

        public async Task<IActionResult> OnPostDeleteAsync(Guid id)
        {
            await UpdateStatusAsync(id, PRN231_WebApp.DTOs.Enums.StatusCode.Deleted, null);
            return RedirectToPage("/Admin/ManageRevenueShare/Index", new
            {
                page = Filter.Page > 0 ? Filter.Page : 1,
                pageSize = Filter.PageSize > 0 ? Filter.PageSize : 10,
                fromDate = Filter.FromDate?.ToString("yyyy-MM-dd"),
                toDate = Filter.ToDate?.ToString("yyyy-MM-dd"),
                statusCode = Filter.StatusCode.HasValue ? (int?)Filter.StatusCode : null
            });
        }

        public async Task<IActionResult> OnPostClearFilterAsync()
        {
            // Đặt lại Filter về trạng thái mặc định
            Filter = new RevenueShareFilterDtoWa
            {
                Page = 1,
                PageSize = 10, // Giá trị mặc định
                FromDate = null,
                ToDate = null,
                StatusCode = null
            };

            await LoadDataAsync();
            return Page(); // Quay lại trang hiện tại với filter đã xóa
        }

        private async Task UpdateStatusAsync(Guid id, StatusCode statusCode, DateTime? paidAt)
        {
            var client = _httpClientFactory.CreateClient();
            var baseUrl = _configuration["ApiSettings:BaseUrl"];
            var updateRequest = new
            {
                Id = id,
                StatusCode = statusCode,
                PaidAt = paidAt
            };

            var response = await client.PostAsJsonAsync($"{baseUrl}/api/RevenueShare/update-status", updateRequest);
            if (!response.IsSuccessStatusCode)
            {
                TempData["Error"] = "Không thể cập nhật trạng thái";
            }

            await LoadDataAsync();
        }

        private async Task LoadDataAsync()
        {
            var client = _httpClientFactory.CreateClient();
            var baseUrl = _configuration["ApiSettings:BaseUrl"];

            var filterResponse = await client.PostAsJsonAsync($"{baseUrl}/api/RevenueShare/filter", Filter);
            if (!filterResponse.IsSuccessStatusCode)
            {
                TempData["Error"] = "Không thể lấy danh sách doanh thu";
                return;
            }

            var filterJson = await filterResponse.Content.ReadAsStringAsync();
            var filterResult = JsonSerializer.Deserialize<FilterResponse>(filterJson, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            Report = new PaginatedResultWa<RevenueShareViewModel>
            {
                Items = filterResult?.Data ?? new List<RevenueShareViewModel>(),
                TotalCount = filterResult?.Total ?? 0,
                Page = Filter.Page,
                PageSize = Filter.PageSize
            };

            var statsResponse = await client.PostAsJsonAsync($"{baseUrl}/api/RevenueShare/statistics", Filter);
            if (statsResponse.IsSuccessStatusCode)
            {
                var statsJson = await statsResponse.Content.ReadAsStringAsync();
                Statistics = JsonSerializer.Deserialize<RevenueShareStatisticDtoWa>(statsJson, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                }) ?? new RevenueShareStatisticDtoWa();
            }
            else
            {
                TempData["Error"] = "Không thể lấy thống kê doanh thu";
            }
        }

        public class RevenueShareViewModel
        {
            public Guid Id { get; set; }
            public string Username { get; set; } = string.Empty;
            public string DocumentTitle { get; set; } = string.Empty;
            public decimal Amount { get; set; }
            public StatusCode StatusCode { get; set; }
            public DateTime? CreatedAt { get; set; }
            public DateTime? PaymentDate { get; set; }
        }

        public class FilterResponse
        {
            public List<RevenueShareViewModel> Data { get; set; } = new();
            public int Total { get; set; }
        }
    }
}