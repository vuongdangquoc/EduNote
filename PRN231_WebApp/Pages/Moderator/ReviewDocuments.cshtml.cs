using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PRN231_WebApp.DTOs.Document;
using PRN231_WebApp.DTOs.Reading;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text.Json;

namespace PRN231_WebApp.Pages.Moderator
{
    public class ReviewDocumentsModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ReviewDocumentsModel(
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

        public async Task<IActionResult> OnGetAsync()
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

            try
            {
                var token = Request.Cookies["AccessToken"];
                var client = _httpClientFactory.CreateClient("ApiClient");
                var apiUrl = $"{GetApiBaseUrl()}/api/";
                client.BaseAddress = new Uri(apiUrl);
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                var response = await client.GetAsync($"Documents/pending");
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
                foreach(var x in Documents)
                {
                    string path = x.FilePath.Replace("\\", "/");
                    x.FilePath = GetApiBaseUrl() + "/Documents/" + path;
                }
            }
            catch (Exception ex)
            {
            }
            return Page();
        }

        public async Task<IActionResult> OnPostApproveAsync(Guid docId)
        {
            var token = Request.Cookies["AccessToken"];
            var client = _httpClientFactory.CreateClient("ApiClient");
            var apiUrl = $"{GetApiBaseUrl()}/api/";
            client.BaseAddress = new Uri(apiUrl);
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            var response = await client.PutAsync($"documents/approve/{docId}", null);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToPage("/Moderator/ReviewDocuments");
            }
            return Page();
        }

        public async Task<IActionResult> OnPostRejectAsync(Guid docId, string reason)
        {
           
            var token = Request.Cookies["AccessToken"];
            var client = _httpClientFactory.CreateClient("ApiClient");
            var apiUrl = $"{GetApiBaseUrl()}/api/";
            client.BaseAddress = new Uri(apiUrl);
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            var response = await client.PutAsync($"documents/reject/{docId}", null);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToPage("/Moderator/ReviewDocuments");
            }
            return Page();
        }
        private string GetApiBaseUrl() => _configuration["ApiSettings:BaseUrl"];
    }
}
