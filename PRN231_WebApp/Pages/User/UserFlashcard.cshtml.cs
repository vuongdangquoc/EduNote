using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http;
using System.Text.Json;

namespace PRN231_WebApp.Pages.User
{
    /// <summary>
    /// Razor Page hiển thị các bộ flashcard thuộc về người dùng và các bộ công khai gần đây.
    /// </summary>
    public class UserFlashcardModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;

        private const int DefaultPageSize = 4;

        public UserFlashcardModel(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        /// <summary>
        /// Danh sách flashcard thuộc người dùng (cần access token).
        /// </summary>
        public List<FlashcardItem> MyFlashcards { get; set; } = new();

        /// <summary>
        /// Danh sách flashcard công khai gần đây (public).
        /// </summary>
        public List<FlashcardItem> FlashcardsRecent { get; set; } = new();

        /// <summary>
        /// Tổng số flashcard của người dùng (phục vụ phân trang).
        /// </summary>
        public int TotalCount { get; set; }

        // Query params hỗ trợ phân trang và tìm kiếm
        [BindProperty(SupportsGet = true)] public bool IsPublic { get; set; } = true;
        [BindProperty(SupportsGet = true)] public string Search { get; set; }
        [BindProperty(SupportsGet = true)] public int PageNumber { get; set; } = 1;
        [BindProperty(SupportsGet = true)] public int PageSize { get; set; } = DefaultPageSize;

        /// <summary>
        /// Hàm xử lý khi tải trang: tải cả danh sách công khai và danh sách người dùng.
        /// </summary>
        public async Task<IActionResult> OnGetAsync()
        {
            if (!User.Identity?.IsAuthenticated ?? true)
            {
                return RedirectToPage("/Login");
            }
            // Lấy HttpClient đã cấu hình RefreshTokenHandler
            var client = _httpClientFactory.CreateClient("ApiClient");

            await LoadRecentPublicFlashcardsAsync();     // không cần token
            await LoadMyFlashcardsAsync(client);         // token sẽ tự được gắn + refresh nếu cần

            return Page();
        }

        /// <summary>
        /// Xử lý khi người dùng nhấn nút "Xóa" trên một bộ flashcard.
        /// </summary>
        /// <param name="id">Id của flashcard muốn xóa</param>
        public async Task<IActionResult> OnPostDeleteAsync(Guid id)
        {
            if (id == Guid.Empty)
            {
                TempData["Error"] = "ID không hợp lệ.";
                return RedirectToPage();
            }

            var client = _httpClientFactory.CreateClient("ApiClient");
            var url = $"{GetApiBaseUrl()}/api/Flashcard/Delete?id={id}";

            try
            {
                var response = await client.DeleteAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    TempData["Success"] = "Đã xóa bộ flashcard thành công.";
                }
                else
                {
                    var errorMsg = await response.Content.ReadAsStringAsync();
                    TempData["Error"] = string.IsNullOrWhiteSpace(errorMsg)
                        ? $"Không thể xóa. Mã lỗi: {response.StatusCode}"
                        : errorMsg;
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Lỗi khi gọi API: {ex.Message}";
            }

            return RedirectToPage();
        }


        /// <summary>
        /// Gọi API lấy flashcard riêng của người dùng.
        /// </summary>
        private async Task LoadMyFlashcardsAsync(HttpClient client)
        {
            var url = $"{GetApiBaseUrl()}/api/Flashcard/private/paged" +
                      $"?isPublic={IsPublic}&pageNumber={PageNumber}&pageSize={PageSize}&search={Search}";

            try
            {
                var response = await client.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                    var stream = await response.Content.ReadAsStreamAsync();
                    var flashcardResponse = await JsonSerializer.DeserializeAsync<FlashcardResponse>(stream, options);

                    MyFlashcards = flashcardResponse?.Data ?? new();
                    TotalCount = flashcardResponse?.Total ?? 0;
                }
                else
                {
                    MyFlashcards = new();
                    TotalCount = 0;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi gọi API flashcard riêng: {ex.Message}");
                MyFlashcards = new();
                TotalCount = 0;
            }
        }

        /// <summary>
        /// Gọi API lấy danh sách flashcard công khai mới nhất.
        /// </summary>
        private async Task LoadRecentPublicFlashcardsAsync()
        {
            var client = _httpClientFactory.CreateClient();
            var url = $"{GetApiBaseUrl()}/api/Flashcard/paged?isPublic=true&pageNumber=1&pageSize=6";

            try
            {
                var response = await client.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                    var stream = await response.Content.ReadAsStreamAsync();
                    var flashcardResponse = await JsonSerializer.DeserializeAsync<FlashcardResponse>(stream, options);

                    FlashcardsRecent = flashcardResponse?.Data ?? new();
                }
                else
                {
                    FlashcardsRecent = new();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi gọi API flashcard công khai: {ex.Message}");
                FlashcardsRecent = new();
            }
        }


        /// <summary>
        /// Lấy URL gốc của API từ appsettings.json.
        /// </summary>
        private string GetApiBaseUrl()
        {
            return _configuration["ApiSettings:BaseUrl"];
        }
    }

    /// <summary>
    /// Kết quả trả về từ API flashcard/paged.
    /// </summary>
    public class FlashcardResponse
    {
        public int Total { get; set; }
        public List<FlashcardItem> Data { get; set; }
    }

    /// <summary>
    /// Flashcard đơn lẻ.
    /// </summary>
    public class FlashcardItem
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public int Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<object> Reports { get; set; }
    }
}
