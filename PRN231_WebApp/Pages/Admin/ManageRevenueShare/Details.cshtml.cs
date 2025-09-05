using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;

namespace PRN231_WebApp.Pages.Admin.ManageRevenueShare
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

		public RevenueShareDetailViewModel Item { get; set; }

		[BindProperty(SupportsGet = true)]
		public Guid Id { get; set; }

		public async Task<IActionResult> OnGetAsync()
		{
			var client = _httpClientFactory.CreateClient();
			var url = _configuration["ApiSettings:BaseUrl"] + $"/api/RevenueShare/{Id}";
			var response = await client.GetAsync(url);

			if (!response.IsSuccessStatusCode)
			{
				TempData["Error"] = "Không tìm th?y m?c.";
				return RedirectToPage("Index");
			}

			var json = await response.Content.ReadAsStringAsync();
			Item = JsonSerializer.Deserialize<RevenueShareDetailViewModel>(json, new JsonSerializerOptions
			{
				PropertyNameCaseInsensitive = true
			});

			return Page();
		}

		public class RevenueShareDetailViewModel
		{
			public string DocumentTitle { get; set; }
			public string Username { get; set; }
			public decimal Amount { get; set; }
			public int StatusCode { get; set; }
			public DateTime CreatedAt { get; set; }
			public DateTime? PaidAt { get; set; }
		}
	}
}
