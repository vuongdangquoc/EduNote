using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Json;
using static PRN231_WebApp.Pages.Admin.ManagePremium.IndexModel;

namespace PRN231_WebApp.Pages.Admin.ManagePremium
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

		public PremiumViewModel Premium { get; set; }

		public async Task<IActionResult> OnGetAsync(Guid id)
		{
			var client = _httpClientFactory.CreateClient();
			var response = await client.GetFromJsonAsync<PremiumViewModel>($"{_configuration["ApiSettings:BaseUrl"]}/api/Premium/{id}");

			if (response == null) return NotFound();
			Premium = response;

			return Page();
		}
	}
}
