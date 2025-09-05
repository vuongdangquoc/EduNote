using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PRN231_WebApp.DTOs.Reading;
using System.Security.Claims;
using System.Text.Json;

namespace PRN231_WebApp.Pages.Moderator
{
    public class ReadingsModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;

        /// <summary>
        /// Constructor khởi tạo HttpClient và cấu hình.
        /// </summary>
        public ReadingsModel(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        /// <summary>
        /// Danh sách các bài đọc được hiển thị.
        /// </summary>
        public List<ReadingItemDto> Readings { get; set; } = new();

        /// <summary>
        /// Số trang hiện tại.
        /// </summary>
        public int PageNumber { get; set; } = 1;

        /// <summary>
        /// Kích thước trang (số lượng bản ghi mỗi trang).
        /// </summary>
        public int PageSize { get; set; } = 6;

        /// <summary>
        /// Tổng số bài đọc tìm được.
        /// </summary>
        public int TotalCount { get; set; }

        /// <summary>
        /// Từ khóa tìm kiếm theo tiêu đề.
        /// </summary>
        [BindProperty(SupportsGet = true)]
        public string? Search { get; set; }

        /// <summary>
        /// Lọc theo loại bài đọc (Premium hoặc Free).
        /// </summary>
        [BindProperty(SupportsGet = true)]
        public bool? IsPremium { get; set; }

        /// <summary>
        /// Xử lý khi GET trang. Gọi API để lấy danh sách bài đọc.
        /// </summary>
        public async Task<IActionResult> OnGetAsync(int pageNumber = 1, int pageSize = 6)
        {
            if (!User.Identity?.IsAuthenticated ?? true)
            {
                return RedirectToPage("/Login");
            }
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            if (role != "2")
            {
                return RedirectToPage("/Error"); // hoặc về Index cũng được
            }
            PageNumber = pageNumber;
            PageSize = pageSize;

            try
            {
                var client = _httpClientFactory.CreateClient();

                var baseUrl = $"{GetApiBaseUrl()}/api/Reading/paged";
                var queryParams = new List<string>
                {
                    $"pageNumber={pageNumber}",
                    $"pageSize={pageSize}"
                };

                if (!string.IsNullOrWhiteSpace(Search))
                {
                    queryParams.Add($"search={Uri.EscapeDataString(Search)}");
                }

                if (IsPremium.HasValue)
                {
                    queryParams.Add($"ispremium={IsPremium.Value.ToString().ToLower()}");
                }

                var finalUrl = $"{baseUrl}?{string.Join("&", queryParams)}";

                var response = await client.GetAsync(finalUrl);

                if (response.IsSuccessStatusCode)
                {
                    var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                    var stream = await response.Content.ReadAsStreamAsync();
                    var readingResponse = await JsonSerializer.DeserializeAsync<ReadingResponseDto>(stream, options);

                    TotalCount = readingResponse?.TongSo ?? 0;
                    Readings = readingResponse?.DuLieu ?? new List<ReadingItemDto>();
                }
                else
                {
                    // Có thể log lỗi nếu cần
                    TotalCount = 0;
                    Readings = new List<ReadingItemDto>();
                    TempData["Error"] = "Không thể lấy dữ liệu bài đọc từ server.";
                }
            }
            catch (Exception ex)
            {
                // Có thể log lỗi ex.Message nếu cần
                TotalCount = 0;
                Readings = new List<ReadingItemDto>();
                TempData["Error"] = "Đã xảy ra lỗi khi kết nối đến server.";
            }
            return Page();
        }

        /// <summary>
        /// Lấy base URL của API từ appsettings.json.
        /// </summary>
        private string GetApiBaseUrl()
        {
            return _configuration["ApiSettings:BaseUrl"] ?? "";
        }
    }
}
