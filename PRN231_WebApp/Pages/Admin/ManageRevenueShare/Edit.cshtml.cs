using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text;
using System.Text.Json;

namespace PRN231_WebApp.Pages.Admin.ManageRevenueShare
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
		public UpdateRevenueShareRequest Input { get; set; } = new();

		public async Task<IActionResult> OnPostAsync()
		{
			var client = _httpClientFactory.CreateClient();
			var url = _configuration["ApiSettings:BaseUrl"] + $"/api/RevenueShare/{Id}";

			var json = JsonSerializer.Serialize(Input);
			var content = new StringContent(json, Encoding.UTF8, "application/json");

			var response = await client.PutAsync(url, content);

			if (response.IsSuccessStatusCode)
			{
				TempData["Message"] = "Cập nhật thành công.";
				return RedirectToPage("Index");
			}

			TempData["Error"] = "Cập nhật thất bại.";
			return Page();
		}

		public class UpdateRevenueShareRequest
		{
			public int StatusCode { get; set; } // 0 = Pending, 1 = Approved, 2 = Rejected
		}
	}
}
