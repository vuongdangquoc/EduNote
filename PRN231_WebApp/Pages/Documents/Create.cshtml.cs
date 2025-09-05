using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;
using System.Text;
using PRN231_WebApp.DTOs.Document;
using System.Net.Http.Headers;
using System.IdentityModel.Tokens.Jwt;

namespace PRN231_WebApp.Pages.Documents
{
    public class CreateModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CreateModel(
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration,
            IHttpContextAccessor httpContextAccessor)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
            _httpContextAccessor = httpContextAccessor;
        }

        [BindProperty]
        public DocumentCreateDTO DocumentCreateDTO { get; set; } = new DocumentCreateDTO();

        [BindProperty]
        public IFormFile? DocumentFile { get; set; }

        [BindProperty]
        public string? BankAccount { get; set; }

        [BindProperty]
        public string? Tags { get; set; }
        public void OnGet()
        {

        }

        public async Task<IActionResult> OnPost()
        {
            var token = Request.Cookies["AccessToken"];
            var client = _httpClientFactory.CreateClient("ApiClient");
            var apiUrl = $"{GetApiBaseUrl()}/api/";
            client.BaseAddress = new Uri(apiUrl);
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            DocumentCreateDTO.Tags = Tags?.Split(',')
                .Select(tag => tag.Trim())
                .Where(tag => !string.IsNullOrEmpty(tag))
                .ToList();
            if (!ModelState.IsValid)
            {
                return Page();
            }
            if (DocumentFile == null || DocumentFile.Length == 0)
            {
                ModelState.AddModelError("DocumentFile", "Please upload a document file.");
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
            form.Add(new StringContent(DocumentCreateDTO.Title), "Title");
            form.Add(new StringContent(DocumentCreateDTO.Description), "Description");
            form.Add(new StringContent(DocumentCreateDTO.Price.ToString()), "Price");
            form.Add(new StringContent(((int)DocumentCreateDTO.Type).ToString()), "Type"); // nếu Type là enum

            // Nếu có Tags (List<string>)
            if (DocumentCreateDTO.Tags != null)
            {
                foreach (var tag in DocumentCreateDTO.Tags)
                {
                    form.Add(new StringContent(tag), "Tags"); // tên key giữ nguyên: "Tags"
                }
            }

            //Solve issue with file upload
            using var fileStream = DocumentFile.OpenReadStream();
            using var fileContent = new StreamContent(fileStream);
            fileContent.Headers.ContentType = MediaTypeHeaderValue.Parse(DocumentFile.ContentType);
            form.Add(fileContent, "file", DocumentFile.FileName);



            var response = await client.PostAsync("Documents", form);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToPage("Index");
            }

            ModelState.AddModelError(string.Empty, "Upload failed.");
            return Page();
        }
        private string GetApiBaseUrl() => _configuration["ApiSettings:BaseUrl"];
    }
}
