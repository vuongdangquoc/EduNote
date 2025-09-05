using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text;
using System.Text.Json;

namespace PRN231_WebApp.Pages.Admin.ManageRevenueShare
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
		public CreateRevenueShareInput Input { get; set; } = new();

		public async Task<IActionResult> OnPostAsync()
		{
			var client = _httpClientFactory.CreateClient();
			var url = _configuration["ApiSettings:BaseUrl"] + "/api/RevenueShare";

			var json = JsonSerializer.Serialize(Input);
			var content = new StringContent(json, Encoding.UTF8, "application/json");

			var response = await client.PostAsync(url, content);

			if (response.IsSuccessStatusCode)
			{
				TempData["Message"] = "T?o m?i thành công.";
				return RedirectToPage("Index");
			}

			TempData["Error"] = "T?o m?i th?t b?i.";
			return Page();
		}

		public class CreateRevenueShareInput
		{
			public Guid DocumentId { get; set; }
			public Guid? UserId { get; set; }
			public decimal Amount { get; set; }
		}
	}
}
