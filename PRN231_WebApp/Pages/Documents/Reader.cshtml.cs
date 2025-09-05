using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PRN231_WebApp.DTOs.Document;
using PRN231_WebApp.DTOs.Enums;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Security.Claims;
using System.Text.Json;

namespace PRN231_WebApp.Pages.Documents
{
    public class ReaderModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ReaderModel(
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration,
            IHttpContextAccessor httpContextAccessor)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
            _httpContextAccessor = httpContextAccessor;
        }
        private readonly string baseAddress = "http://localhost:5197/api/";
        private readonly string baseFile = "http://localhost:5197/Documents/";

        [BindProperty]
        public string FilePath { get; set; }

        [BindProperty]
        public string ErrorMessage { get; set; }

        [BindProperty]
        public bool IsUserAccess { get; set; }
        public async Task<IActionResult> OnGet(Guid id)
        {

            var token = Request.Cookies["AccessToken"];
            var client = _httpClientFactory.CreateClient("ApiClient");
            var apiUrl = $"{GetApiBaseUrl()}/api/";
            client.BaseAddress = new Uri(apiUrl);

            var response = await client.GetAsync($"documents/{id}");
            var data = await response.Content.ReadAsStringAsync();
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
            var document = JsonSerializer.Deserialize<DocumentDetailResponseDTO>(data, options);
            if (document == null)
            {
                return RedirectToPage("Detail", new { id = id });
            }
            if (document.Type == DocumentType.Free)
            {
                IsUserAccess = true;
            }

            if (document.Type == DocumentType.Premium)
            {
                var res = await client.GetAsync($"documents/check_user_access?&documentId={id}");
                if (res.StatusCode == HttpStatusCode.Unauthorized)
                {
                    IsUserAccess = false;
                }
                else if (res.StatusCode == HttpStatusCode.OK) { IsUserAccess = true; }
                if (!res.IsSuccessStatusCode)
                {
                    ModelState.AddModelError(string.Empty, "Lỗi khi kiểm tra quyền truy cập.");
                    return RedirectToPage("Detail", new { id = id });
                }

            }

            if (IsUserAccess == false)
            {
                return RedirectToPage("Detail", new { id = id });
            }

            string path = document.FilePath.Replace("\\","/");

            FilePath = GetApiBaseUrl()+"/Documents/" + path;

            ViewData["DocumentName"] = document.Title;
            ViewData["DocumentId"] = id;

            return Page();
        }
        private string GetApiBaseUrl()
        {
            return _configuration["ApiSettings:BaseUrl"];
        }
    }
}
