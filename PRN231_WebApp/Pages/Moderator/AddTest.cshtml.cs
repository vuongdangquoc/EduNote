using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text;

namespace PRN231_WebApp.Pages.Moderator
{
    public class AddTestModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;

        public AddTestModel(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        /// <summary>
        /// Dữ liệu bài đọc bind từ form.
        /// </summary>
        [BindProperty]
        public TestCreateModel Test { get; set; } = new()
        {
            Questions = new List<QuestionCreateModel>
            {
                new QuestionCreateModel()
            }
        };

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var client = _httpClientFactory.CreateClient("ApiClient");
            var apiUrl = $"{_configuration["ApiSettings:BaseUrl"]}/api/test/create";

            var json = JsonSerializer.Serialize(Test, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PostAsync(apiUrl, content);

            if (response.IsSuccessStatusCode)
            {
                TempData["Success"] = "Tạo bài kiểm tra thành công!";
                return RedirectToPage("/Moderator/AddTest");
            }

            var error = await response.Content.ReadAsStringAsync();
            ModelState.AddModelError(string.Empty, !string.IsNullOrWhiteSpace(error) ? error : "Tạo bài đọc thất bại.");
            return Page();
        }
    }

    public class TestCreateModel
    {
        [Required]
        public string Title { get; set; }

        public string Description { get; set; }

        public int DurationTimeInSecond { get; set; }

        public bool IsPremium { get; set; }

        public List<QuestionCreateModel> Questions { get; set; } = new();
    }
}
