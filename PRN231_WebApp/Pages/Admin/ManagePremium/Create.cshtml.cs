using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text;
using System.Text.Json;
using static PRN231_WebApp.Pages.Admin.ManagePremium.IndexModel;

namespace PRN231_WebApp.Pages.Admin.ManagePremium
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
		public PremiumViewModel Premium { get; set; }

		public void OnGet() { }

		public async Task<IActionResult> OnPostAsync()
		{
			var client = _httpClientFactory.CreateClient();
			var content = new StringContent(JsonSerializer.Serialize(Premium), Encoding.UTF8, "application/json");

			var response = await client.PostAsync($"{_configuration["ApiSettings:BaseUrl"]}/api/Premium", content);

			if (response.IsSuccessStatusCode)
				return RedirectToPage("Index");

			ModelState.AddModelError(string.Empty, "T?o gói th?t b?i.");
			return Page();
		}
	}
}
