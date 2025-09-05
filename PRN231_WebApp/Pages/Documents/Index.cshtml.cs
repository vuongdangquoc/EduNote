using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PRN231_WebApp.DTOs.Document;
using System.IdentityModel.Tokens.Jwt;
using System.Net.Http.Headers;
using System.Text.Json;

namespace PRN231_WebApp.Pages
{
    public class DocumentsModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public DocumentsModel(
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration,
            IHttpContextAccessor httpContextAccessor)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
            _httpContextAccessor = httpContextAccessor;
        }
        public List<DocumentResponseDTO> Documents { get; set; } = new List<DocumentResponseDTO>();
        public int TotalCount { get; set; }

        [BindProperty(SupportsGet = true)]
        public DocumentFilterRequest FilterRequest { get; set; }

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
                if (FilterRequest.Sort != null)
                {
                    queryParams.Add($"Sort={FilterRequest.Sort}");
                }
                if (FilterRequest.Type != null)
                {
                    queryParams.Add($"Type={FilterRequest.Type}");
                }

                queryParams.Add($"Page={FilterRequest.Page}");

                queryParams.Add($"PageSize={FilterRequest.PageSize}");

                queryString = queryParams.Any() ? "?" + string.Join("&", queryParams) : string.Empty;
            }

            // Make API call
            var response = await client.GetAsync($"Documents{queryString}");
            var data = await response.Content.ReadAsStringAsync();
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
            var documentList = JsonSerializer.Deserialize<DocumentListResponse>(data, options);
            if (documentList != null)
            {
                Documents = documentList.Items;
                TotalCount = documentList.TotalCount;
            }
        }
        private string GetApiBaseUrl() => _configuration["ApiSettings:BaseUrl"];

    }
}
