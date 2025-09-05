using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;
using System.Text;
using PRN231_WebApp.DTOs.Document;
using System.Net.Http.Headers;
using System.IdentityModel.Tokens.Jwt;

namespace PRN231_WebApp.Pages.Documents
{
    public class EditModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public EditModel(
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration,
            IHttpContextAccessor httpContextAccessor)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
            _httpContextAccessor = httpContextAccessor;
        }

        [BindProperty]
        public DocumentEditDTO DocumentEditDTO { get; set; } = new DocumentEditDTO();

        [BindProperty]
        public IFormFile? DocumentFile { get; set; }

        [BindProperty]
        public string? BankAccount { get; set; }

        [BindProperty]
        public string? Tags { get; set; }

        [BindProperty]
        public string? FilePath { get; set; }

        public async Task OnGet(Guid id)
        {
            var token = Request.Cookies["AccessToken"];
            var client = _httpClientFactory.CreateClient("ApiClient");
            var apiUrl = $"{GetApiBaseUrl()}/api/";
            client.BaseAddress = new Uri(apiUrl);
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await client.GetAsync($"documents/detail/{id}");
            var data = await response.Content.ReadAsStringAsync();
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
            var document = JsonSerializer.Deserialize<DocumentResponseDTO>(data, options);
            if (document != null)
            {
                DocumentEditDTO.ID = id;
                DocumentEditDTO.Title = document.Title;
                DocumentEditDTO.Description = document.Description;
                DocumentEditDTO.Tags = document.Tags;
                DocumentEditDTO.Price = document.Price;
                DocumentEditDTO.FilePath = document.FilePath;
                DocumentEditDTO.Type = document.Type;
                Tags = string.Join(", ", document.Tags ?? new List<string>());
                string path = document.FilePath.Replace("\\", "/");
                FilePath = GetApiBaseUrl()+ "/Documents/" + path;
            }
        }

        public async Task<IActionResult> OnPost()
        {
            var token = Request.Cookies["AccessToken"];
            var client = _httpClientFactory.CreateClient("ApiClient");
            var apiUrl = $"{GetApiBaseUrl()}/api/";
            client.BaseAddress = new Uri(apiUrl);
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            DocumentEditDTO.Tags = Tags?.Split(',')
                .Select(tag => tag.Trim())
                .Where(tag => !string.IsNullOrEmpty(tag))
                .ToList();
            if (!ModelState.IsValid)
            {
                return Page();
            }

            if (BankAccount != null)
            {
                var requestBody = new
                {
                    bankAccount = BankAccount
                };
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };
                var jsonContent = new StringContent(JsonSerializer.Serialize(requestBody, options), Encoding.UTF8, "application/json");
                var res = await client.PostAsync("AppUser/update-bank-account", jsonContent);
                Console.WriteLine(res.StatusCode);
            }

            using var form = new MultipartFormDataContent();

            // Add các trường đơn (không phải danh sách)
            form.Add(new StringContent(DocumentEditDTO.ID.ToString()), "ID");
            form.Add(new StringContent(DocumentEditDTO.Title), "Title");
            form.Add(new StringContent(DocumentEditDTO.Description), "Description");
            form.Add(new StringContent(DocumentEditDTO.Price.ToString()), "Price");
            form.Add(new StringContent(((int)DocumentEditDTO.Type).ToString()), "Type"); // nếu Type là enum

            // Nếu có Tags (List<string>)
            if (DocumentEditDTO.Tags != null)
            {
                foreach (var tag in DocumentEditDTO.Tags)
                {
                    form.Add(new StringContent(tag), "Tags"); // tên key giữ nguyên: "Tags"
                }
            }

            if (DocumentFile != null && DocumentFile.Length != 0)
            {
                //Solve issue with file upload
                using var fileStream = DocumentFile.OpenReadStream();
                using var fileContent = new StreamContent(fileStream);
                fileContent.Headers.ContentType = MediaTypeHeaderValue.Parse(DocumentFile.ContentType);
                form.Add(fileContent, "file", DocumentFile.FileName);
            }                

            var response = await client.PutAsync($"Documents/{DocumentEditDTO.ID}", form);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToPage("MyDocuments");
            }

            ModelState.AddModelError(string.Empty, "Upload failed.");
            return Page();
        }
        private string GetApiBaseUrl() => _configuration["ApiSettings:BaseUrl"];

    }
}
