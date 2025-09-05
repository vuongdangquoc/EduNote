using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PRN231_WebApp.DTOs.Enums;
using System.Net.Http.Headers;
using System.Text.Json;

namespace PRN231_WebApp.Pages
{
    public class FlashcardsModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public FlashcardsModel(
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration,
            IHttpContextAccessor httpContextAccessor)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
            _httpContextAccessor = httpContextAccessor;
        }
        public List<FlashcardItem> Flashcards { get; set; } = new List<FlashcardItem>();
        public int TotalCount { get; set; }

        [BindProperty(SupportsGet = true)]
        public FLashcardFilterRequest FilterRequest { get; set; }
        public async Task OnGet()
        {
            var token = Request.Cookies["AccessToken"];
            var client = _httpClientFactory.CreateClient("ApiClient");
            var apiUrl = $"{GetApiBaseUrl()}/api/";
            client.BaseAddress = new Uri(apiUrl);
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            var queryString = string.Empty;
            if (FilterRequest != null)
            {
                FilterRequest.PageSize = 10;
                var queryParams = new List<string>();
                if (!string.IsNullOrEmpty(FilterRequest.Search))
                {
                    queryParams.Add($"Search={Uri.EscapeDataString(FilterRequest.Search)}");
                }

                queryParams.Add($"Page={FilterRequest.Page}");

                queryParams.Add($"PageSize={FilterRequest.PageSize}");

                queryString = queryParams.Any() ? "?" + string.Join("&", queryParams) : string.Empty;
            }

            // Make API call
            var response = await client.GetAsync($"Flashcard/paged{queryString}");
            var data = await response.Content.ReadAsStringAsync();
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
            var list = JsonSerializer.Deserialize<FlashcardPagedResponse>(data, options);
            if (list != null)
            {
                Flashcards = list.Data;
                TotalCount = list.Total;
            }
        }
        private string GetApiBaseUrl() => _configuration["ApiSettings:BaseUrl"];
    }

    public class FlashcardPagedResponse
    {
        public int Total { get; set; }
        public List<FlashcardItem> Data { get; set; } = new();
    }

    public class FLashcardFilterRequest
    {
        public string? Search { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

    }
    public class FlashcardItem
    {
        public Guid ID { get; set; }
        public string Title { get; set; } = "";
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; }
        public StatusCode Status { get; set; } 
        public List<object> Reports { get; set; } = new(); // tuỳ kiểu dữ liệu
        public FlashcardUser User { get; set; } = new();
    }

    public class FlashcardUser
    {
        public string Username { get; set; } = "";
        public string Id { get; set; } = "";
    }
}
