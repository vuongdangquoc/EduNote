using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using static PRN231_WebApp.Pages.Moderator.EditReadingModel;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text;

namespace PRN231_WebApp.Pages.Moderator
{
    public class EditTestModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;

        public EditTestModel(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        [BindProperty(SupportsGet = true)]
        public Guid Id { get; set; }

        [BindProperty]
        public TestEditModel Test { get; set; } = new();

        public async Task<IActionResult> OnGetAsync()
        {
            var client = _httpClientFactory.CreateClient("ApiClient");
            var url = $"{_configuration["ApiSettings:BaseUrl"]}/api/test/{Id}";

            var res = await client.GetAsync(url);
            if (!res.IsSuccessStatusCode) return NotFound();

            var json = await res.Content.ReadAsStringAsync();
            var data = JsonSerializer.Deserialize<TestEditModel>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (data == null) return NotFound();

            Test = data;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();

            var client = _httpClientFactory.CreateClient("ApiClient");
            var url = $"{_configuration["ApiSettings:BaseUrl"]}/api/test/{Id}";

            var json = JsonSerializer.Serialize(Test, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var res = await client.PutAsync(url, content);

            if (res.IsSuccessStatusCode)
            {
                TempData["Success"] = "Cập nhật bài kiểm tra thành công!";
                return RedirectToPage("/Moderator/EditTest", new { Id });
            }

            var error = await res.Content.ReadAsStringAsync();
            ModelState.AddModelError(string.Empty, !string.IsNullOrWhiteSpace(error) ? error : "Lỗi khi cập nhật bài kiểm tra.");
            return RedirectToPage("/Moderator/EditTest", new { Id });
        }

        public class TestEditModel
        {
            [Required] public string Title { get; set; }
            public string Description { get; set; }
            public int DurationTimeInSecond { get; set; }

            public bool IsPremium { get; set; }
            public List<QuestionEditModel> Questions { get; set; } = new();
        }
    }
}