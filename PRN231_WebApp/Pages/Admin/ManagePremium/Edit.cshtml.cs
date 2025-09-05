using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using static PRN231_WebApp.Pages.Admin.ManagePremium.IndexModel;

namespace PRN231_WebApp.Pages.Admin.ManagePremium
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
		public PremiumViewModel Premium { get; set; }

		public async Task<IActionResult> OnGetAsync(Guid id)
		{
			var client = _httpClientFactory.CreateClient();
			var response = await client.GetFromJsonAsync<PremiumViewModel>($"{_configuration["ApiSettings:BaseUrl"]}/api/Premium/{id}");

			if (response == null) return NotFound();
			Premium = response;

			return Page();
		}

		public async Task<IActionResult> OnPostAsync()
		{
			var client = _httpClientFactory.CreateClient();
			var content = new StringContent(JsonSerializer.Serialize(Premium), Encoding.UTF8, "application/json");

			var response = await client.PutAsync($"{_configuration["ApiSettings:BaseUrl"]}/api/Premium/{Premium.Id}", content);

			if (response.IsSuccessStatusCode)
				return RedirectToPage("Index");

			ModelState.AddModelError(string.Empty, "C?p nh?t th?t b?i.");
			return Page();
		}
	}
}
