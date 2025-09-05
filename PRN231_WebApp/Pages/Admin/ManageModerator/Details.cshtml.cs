using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Headers;
using System.Text.Json;

namespace PRN231_WebApp.Pages.Admin.ManageModerator
{
	public class DetailsModel : PageModel
	{
		private readonly IHttpClientFactory _httpClientFactory;
		private readonly IConfiguration _configuration;

		public DetailsModel(IHttpClientFactory httpClientFactory, IConfiguration configuration)
		{
			_httpClientFactory = httpClientFactory;
			_configuration = configuration;
		}

		public ModeratorDetailsViewModel Moderator { get; set; }

		[BindProperty(SupportsGet = true)]
		public Guid Id { get; set; }

		public async Task<IActionResult> OnGetAsync()
		{
			var client = _httpClientFactory.CreateClient();
			var apiUrl = _configuration["ApiSettings:BaseUrl"] + $"/api/ModeratorManage/{Id}";

			var response = await client.GetAsync(apiUrl);

			if (!response.IsSuccessStatusCode)
			{
				TempData["Error"] = "Không tìm th?y moderator.";
				return RedirectToPage("Index");
			}

			var json = await response.Content.ReadAsStringAsync();
			Moderator = JsonSerializer.Deserialize<ModeratorDetailsViewModel>(json, new JsonSerializerOptions
			{
				PropertyNameCaseInsensitive = true
			});

			return Page();
		}

		public class ModeratorDetailsViewModel
		{
			public Guid Id { get; set; }
			public string Username { get; set; }
			public string Email { get; set; }
			public bool IsActive { get; set; }
			public int Role { get; set; }
			public DateTime CreatedAt { get; set; }
		}
	}
}
