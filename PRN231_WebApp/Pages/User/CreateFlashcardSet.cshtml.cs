using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.Net.Http;
using System.Text;
using System.Text.Json;

namespace PRN231_WebApp.Pages.User
{
    /// <summary>
    /// Razor Page cho phép người dùng tạo bộ flashcard mới và thêm flashcard vào đó.
    /// </summary>
    public class CreateFlashcardSetModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;

        public CreateFlashcardSetModel(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        /// <summary>
        /// Dữ liệu bộ flashcard cần tạo (bind từ form).
        /// </summary>
        [BindProperty]
        public FlashcardSetCreate FlashcardSet { get; set; } = new()
        {
            Flashcards = new List<FlashcardCreate>
            {
                new FlashcardCreate() // render sẵn 1 flashcard khi load trang
            }
        };

        /// <summary>
        /// Xử lý khi tải trang tạo bộ flashcard (GET).
        /// </summary>
        public async Task<IActionResult> OnGetAsync()
        {
            if (!User.Identity?.IsAuthenticated ?? true)
            {
                return RedirectToPage("/Login");
            }
            return Page(); // Không cần kiểm tra token nữa
        }

        /// <summary>
        /// Xử lý khi người dùng gửi form tạo flashcard (POST).
        /// </summary>
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var client = _httpClientFactory.CreateClient("ApiClient");
            var apiUrl = $"{GetApiBaseUrl()}/api/Flashcard/create";

            var content = JsonSerializer.Serialize(FlashcardSet, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            var jsonContent = new StringContent(content, Encoding.UTF8, "application/json");

            var response = await client.PostAsync(apiUrl, jsonContent);

            if (response.IsSuccessStatusCode)
            {
                TempData["Success"] = "Tạo bộ flashcard thành công!";
                return RedirectToPage("/User/CreateFlashcardSet");
            }

            // Đọc nội dung lỗi từ API
            var error = await response.Content.ReadAsStringAsync();
            if (!string.IsNullOrWhiteSpace(error))
            {
                ModelState.AddModelError(string.Empty, error);
            }
            else
            {
                ModelState.AddModelError(string.Empty, $"Không thể tạo bộ flashcard. Mã lỗi: {response.StatusCode}");
            }

            return Page();
        }


        /// <summary>
        /// Lấy URL gốc của API từ file cấu hình.
        /// </summary>
        private string GetApiBaseUrl() => _configuration["ApiSettings:BaseUrl"];
    }

    /// <summary>
    /// Dữ liệu tạo một bộ flashcard.
    /// </summary>
    public class FlashcardSetCreate
    {
        [Required]
        [MaxLength(255)]
        public string Title { get; set; }

        public string? Description { get; set; }

        [Required]
        public bool IsPublic { get; set; }

        public List<FlashcardCreate> Flashcards { get; set; } = new();
    }

    /// <summary>
    /// Dữ liệu tạo một flashcard.
    /// </summary>
    public class FlashcardCreate
    {
        [Required]
        public string Term { get; set; }

        [Required]
        public string Definition { get; set; }
    }
}
