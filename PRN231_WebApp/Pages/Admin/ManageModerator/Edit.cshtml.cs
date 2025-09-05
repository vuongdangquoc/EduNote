using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace PRN231_WebApp.Pages.Admin.ManageModerator
{
	public class EditModel : PageModel
	{
		private readonly IHttpClientFactory _httpClientFactory;
		private readonly IConfiguration _configuration;

		public EditModel(IHttpClientFactory httpClientFactory, IConfiguration configuration)
		{
			_httpClientFactory = httpClientFactory;
			_configuration = configuration;
		}

		[BindProperty(SupportsGet = true)]
		public Guid Id { get; set; }

		[BindProperty]
		public UpdateModeratorRequest Input { get; set; } = new();

		public async Task<IActionResult> OnGetAsync()
		{
			var client = _httpClientFactory.CreateClient();
			var apiUrl = _configuration["ApiSettings:BaseUrl"] + $"/api/ModeratorManage/{Id}";

			var response = await client.GetAsync(apiUrl);

			if (!response.IsSuccessStatusCode)
			{
				TempData["Error"] = "Không tìm thấy moderator.";
				return RedirectToPage("Index");
			}

			var json = await response.Content.ReadAsStringAsync();
			Input = JsonSerializer.Deserialize<UpdateModeratorRequest>(json, new JsonSerializerOptions
			{
				PropertyNameCaseInsensitive = true
			}) ?? new();

			return Page();
		}

		public async Task<IActionResult> OnPostAsync()
		{
			var client = _httpClientFactory.CreateClient();
			var apiUrl = _configuration["ApiSettings:BaseUrl"] + $"/api/ModeratorManage/{Id}";

			var json = JsonSerializer.Serialize(Input);
			var content = new StringContent(json, Encoding.UTF8, "application/json");

			var response = await client.PutAsync(apiUrl, content);

			if (response.IsSuccessStatusCode)
			{
				TempData["Message"] = "Cập nhật thành công.";
				return RedirectToPage("Index");
			}

			TempData["Error"] = "Cập nhật thất bại.";
			return Page();
		}

		public class UpdateModeratorRequest
		{
			public bool IsActive { get; set; }
		}
	}
}
