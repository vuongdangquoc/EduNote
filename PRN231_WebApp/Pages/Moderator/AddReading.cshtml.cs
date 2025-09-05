using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.Net.Http;
using System.Text;
using System.Text.Json;

namespace PRN231_WebApp.Pages.Moderator
{
    public class AddReadingModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;

        public AddReadingModel(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        /// <summary>
        /// Dữ liệu bài đọc bind từ form.
        /// </summary>
        [BindProperty]
        public ReadingCreateModel Reading { get; set; } = new()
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
            var apiUrl = $"{_configuration["ApiSettings:BaseUrl"]}/api/reading/create";

            var json = JsonSerializer.Serialize(Reading, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PostAsync(apiUrl, content);

            if (response.IsSuccessStatusCode)
            {
                TempData["Success"] = "Tạo bài đọc thành công!";
                return RedirectToPage("/Moderator/AddReading");
            }

            var error = await response.Content.ReadAsStringAsync();
            ModelState.AddModelError(string.Empty, !string.IsNullOrWhiteSpace(error) ? error : "Tạo bài đọc thất bại.");
            return Page();
        }
    }

    public class ReadingCreateModel
    {
        [Required]
        public string Title { get; set; }

        [Required]
        public string Content { get; set; }

        public string Description { get; set; }

        public bool IsPremium { get; set; }

        public List<QuestionCreateModel> Questions { get; set; } = new();
    }

    public class QuestionCreateModel
    {
        [Required]
        public string QuestionText { get; set; }

        [Required]
        public int QuestionType { get; set; } // 1: trắc nghiệm, 2: tự luận

        public string? OptionA { get; set; }
        public string? OptionB { get; set; }
        public string? OptionC { get; set; }
        public string? OptionD { get; set; }
        public string? CorrectOption { get; set; }

        public string? Answer { get; set; }
    }
}
