using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PRN231_WebApp.DTOs.Reading;
using PRN231_WebApp.DTOs.Test;

namespace PRN231_WebApp.Pages
{
    public class TestPracticeDetailModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;

        /// <summary>
        /// Khởi tạo model với dependency injection cho HTTP client và cấu hình.
        /// </summary>
        /// <param name="httpClientFactory">Factory để tạo HTTP client.</param>
        /// <param name="configuration">Cấu hình để đọc base URL từ appsettings.</param>
        public TestPracticeDetailModel(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        /// <summary>
        /// ID của bài đọc, lấy từ query string (?id=...).
        /// </summary>
        [BindProperty(SupportsGet = true)]
        public Guid Id { get; set; }

        /// <summary>
        /// Dữ liệu chi tiết của bài đọc (bao gồm nội dung và danh sách câu hỏi).
        /// </summary>
        public TestDetailResponse Test { get; set; }

        /// <summary>
        /// Gửi request đến API để lấy thông tin chi tiết bài đọc.
        /// </summary>
        /// <returns>Trang chi tiết nếu thành công; nếu không thì chuyển đến trang lỗi.</returns>
        public async Task<IActionResult> OnGetAsync()
        {
            var baseUrl = _configuration["ApiSettings:BaseUrl"];
            var client = _httpClientFactory.CreateClient("ApiClient");

            var response = await client.GetAsync($"{baseUrl}/api/test/{Id}");

            if (response.IsSuccessStatusCode)
            {
                Test = await response.Content.ReadFromJsonAsync<TestDetailResponse>();
                return Page();
            }
            else
            {
                // Nếu gọi API thất bại, chuyển hướng đến trang lỗi
                return RedirectToPage("/Error");
            }
        }
    }
}
