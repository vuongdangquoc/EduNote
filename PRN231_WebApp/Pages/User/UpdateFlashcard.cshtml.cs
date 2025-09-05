using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Json;

namespace PRN231_WebApp.Pages.User
{
    public class UpdateFlashcardModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;

        public UpdateFlashcardModel(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        [BindProperty(SupportsGet = true)]
        public Guid Id { get; set; }

        [BindProperty]
        public FlashcardSetDto FlashcardSet { get; set; } = new();

        public async Task<IActionResult> OnGetAsync()
        {
            if (!User.Identity?.IsAuthenticated ?? true)
            {
                return RedirectToPage("/Login");
            }
            var client = _httpClientFactory.CreateClient("ApiClient");
            var apiUrl = $"{_configuration["ApiSettings:BaseUrl"]}/api/Flashcard/get-by-setId?id={Id}";

            var response = await client.GetAsync(apiUrl);

            if (!response.IsSuccessStatusCode)
            {
                return NotFound("Không tìm thấy bộ flashcard.");
            }

            var apiResult = await response.Content.ReadFromJsonAsync<ApiResponse<FlashcardSetDto>>();
            if (apiResult == null || !apiResult.Status || apiResult.Data == null)
            {
                return NotFound("Dữ liệu không hợp lệ.");
            }

            FlashcardSet = apiResult.Data;

            // Gán SetId cho từng flashcard (do API không trả về)
            foreach (var flashcard in FlashcardSet.Flashcards)
            {
                flashcard.SetId = Id;
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var client = _httpClientFactory.CreateClient("ApiClient");
            var apiUrl = $"{_configuration["ApiSettings:BaseUrl"]}/api/Flashcard/Update";

            var response = await client.PutAsJsonAsync(apiUrl, FlashcardSet);

            if (!response.IsSuccessStatusCode)
            {
                // 🟡 Đọc nội dung phản hồi lỗi từ API (ví dụ: "Bạn không có quyền...")
                var errorMessage = await response.Content.ReadAsStringAsync();

                // Nếu có nội dung lỗi thì hiển thị ra giao diện
                if (!string.IsNullOrWhiteSpace(errorMessage))
                {
                    ModelState.AddModelError(string.Empty, errorMessage);
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Cập nhật thất bại.");
                }

                return Page();
            }

            TempData["Success"] = "Cập nhật thành công.";
            return Page();
        }


        public class ApiResponse<T>
        {
            public bool Status { get; set; }
            public T? Data { get; set; }
        }

        public class FlashcardSetDto
        {
            public Guid Id { get; set; }
            public string Title { get; set; } = "";
            public string Description { get; set; } = "";
            public bool IsPublic { get; set; }
            public List<FlashcardDto> Flashcards { get; set; } = new();
        }

        public class FlashcardDto
        {
            public Guid Id { get; set; }
            public Guid SetId { get; set; } // bắt buộc cho update
            public string Term { get; set; } = "";
            public string Definition { get; set; } = "";
        }
    }
}
