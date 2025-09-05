using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace PRN231_WebApp.Pages.Admin.ManageModerator
{
	public class CreateModel : PageModel
	{
		private readonly IHttpClientFactory _httpClientFactory;
		private readonly IConfiguration _configuration;

		public CreateModel(IHttpClientFactory httpClientFactory, IConfiguration configuration)
		{
			_httpClientFactory = httpClientFactory;
			_configuration = configuration;
		}

		[BindProperty]
		public CreateModeratorRequest Input { get; set; } = new();

		public void OnGet() { }

		public async Task<IActionResult> OnPostAsync()
		{
			if (!ModelState.IsValid) return Page();

			var client = _httpClientFactory.CreateClient();
			var apiUrl = _configuration["ApiSettings:BaseUrl"] + "/api/ModeratorManage";

			var json = JsonSerializer.Serialize(Input);
			var content = new StringContent(json, Encoding.UTF8, "application/json");

			var response = await client.PostAsync(apiUrl, content);

			if (response.IsSuccessStatusCode)
			{
				TempData["Message"] = "Tạo moderator thành công.";
				return RedirectToPage("Index");
			}

			TempData["Error"] = "Tạo moderator thất bại.";
			return Page();
		}

		public class CreateModeratorRequest
		{
			public string Username { get; set; }
			public string Email { get; set; }
			public string Password { get; set; }
		}
	}
}
