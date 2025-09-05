using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Text;
using System.Text.Json;
using static PRN231_WebApp.Pages.Admin.ManageSystemError.IndexModel;

namespace PRN231_WebApp.Pages.Admin.ManageSystemError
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

		[BindProperty]
		public SystemErrorViewModel Report { get; set; }

		public List<SelectListItem> StatusOptions { get; set; } = new();
		public List<SelectListItem> ModeratorOptions { get; set; } = new();

		public async Task<IActionResult> OnGetAsync(Guid id)
		{
			var client = _httpClientFactory.CreateClient();

			// L?y report theo id
			var response = await client.GetFromJsonAsync<SystemErrorViewModel>(
				$"{_configuration["ApiSettings:BaseUrl"]}/api/Report/{id}"
			);

			if (response == null) return NotFound();
			Report = response;

			LoadStatusOptions();
			await LoadModeratorOptionsAsync(); // ? load t? API th?t

			return Page();
		}

		public async Task<IActionResult> OnPostAsync()
		{
			var client = _httpClientFactory.CreateClient();

			var content = new StringContent(
				JsonSerializer.Serialize(Report),
				Encoding.UTF8,
				"application/json"
			);

			var response = await client.PutAsync(
				$"{_configuration["ApiSettings:BaseUrl"]}/api/Report/{Report.Id}",
				content
			);

			if (response.IsSuccessStatusCode)
				return RedirectToPage("Index");

			ModelState.AddModelError(string.Empty, "C?p nh?t th?t b?i.");

			LoadStatusOptions();
			await LoadModeratorOptionsAsync(); // ? reload n?u l?i

			return Page();
		}


		private void LoadStatusOptions()
		{
			StatusOptions = new List<SelectListItem>
			{
				new("Pending", "0"),
				new("Approved", "1"),
				new("Rejected", "-1")
			};
		}

		private async Task LoadModeratorOptionsAsync()
		{
			var client = _httpClientFactory.CreateClient();

			var moderators = await client.GetFromJsonAsync<List<ModeratorDto>>(
				$"{_configuration["ApiSettings:BaseUrl"]}/api/ModeratorManage"
			);

			ModeratorOptions = new List<SelectListItem>
	{
		new("Ch?a gán", "") // option default
    };

			if (moderators != null)
			{
				ModeratorOptions.AddRange(
					moderators.Select(m => new SelectListItem
					{
						Text = m.Username,
						Value = m.Id.ToString()
					})
				);
			}
		}

		// DTO nh? ?? map API Moderator
		public class ModeratorDto
		{
			public Guid Id { get; set; }
			public string Username { get; set; }
		}

	}
}
