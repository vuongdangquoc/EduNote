using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.Net.Http;
using System.Text;
using System.Text.Json;

namespace PRN231_WebApp.Pages.Moderator
{
    public class EditReadingModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;

        public EditReadingModel(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        [BindProperty(SupportsGet = true)]
        public Guid Id { get; set; }

        [BindProperty]
        public ReadingEditModel Reading { get; set; } = new();

        public async Task<IActionResult> OnGetAsync()
        {
            var client = _httpClientFactory.CreateClient("ApiClient");
            var url = $"{_configuration["ApiSettings:BaseUrl"]}/api/reading/{Id}";

            var res = await client.GetAsync(url);
            if (!res.IsSuccessStatusCode) return NotFound();

            var json = await res.Content.ReadAsStringAsync();
            var data = JsonSerializer.Deserialize<ReadingEditModel>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (data == null) return NotFound();

            Reading = data;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();

            var client = _httpClientFactory.CreateClient("ApiClient");
            var url = $"{_configuration["ApiSettings:BaseUrl"]}/api/reading/{Id}";

            var json = JsonSerializer.Serialize(Reading, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var res = await client.PutAsync(url, content);

            if (res.IsSuccessStatusCode)
            {
                TempData["Success"] = "Cập nhật bài đọc thành công!";
                return RedirectToPage("/Moderator/EditReading", new { Id });
            }

            var error = await res.Content.ReadAsStringAsync();
            ModelState.AddModelError(string.Empty, !string.IsNullOrWhiteSpace(error) ? error : "Lỗi khi cập nhật bài đọc.");
            return RedirectToPage("/Moderator/EditReading", new { Id });
        }

        public class ReadingEditModel
        {
            [Required] public string Title { get; set; }
            [Required] public string Content { get; set; }
            public string Description { get; set; }
            public bool IsPremium { get; set; }
            public List<QuestionEditModel> Questions { get; set; } = new();
        }

        public class QuestionEditModel
        {
            [Required] public string QuestionText { get; set; }
            [Required] public int QuestionType { get; set; } // 1: trắc nghiệm, 2: điền đáp án
            public string? OptionA { get; set; }
            public string? OptionB { get; set; }
            public string? OptionC { get; set; }
            public string? OptionD { get; set; }
            public string? CorrectOption { get; set; }
            public string? Answer { get; set; }
        }
    }
}
