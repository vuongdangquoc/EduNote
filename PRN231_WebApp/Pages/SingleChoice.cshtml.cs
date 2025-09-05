using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace PRN231_WebApp.Pages
{
    public class SingleChoiceModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;

        public SingleChoiceModel(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        [BindProperty(SupportsGet = true)]
        public Guid Id { get; set; }

        public FlashcardSetDto? FlashcardSet { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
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
            public string Term { get; set; } = "";
            public string Definition { get; set; } = "";
        }
    }
}
