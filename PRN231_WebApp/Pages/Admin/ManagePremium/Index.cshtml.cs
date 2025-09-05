using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.Json;

namespace PRN231_WebApp.Pages.Admin.ManagePremium
{
	[Authorize]
	public class IndexModel : PageModel
	{
		private readonly IHttpClientFactory _httpClientFactory;
		private readonly IConfiguration _configuration;

		public IndexModel(IHttpClientFactory httpClientFactory, IConfiguration configuration)
		{
			_httpClientFactory = httpClientFactory;
			_configuration = configuration;
		}

		public List<PremiumViewModel> Premiums { get; set; } = new();

		[BindProperty(SupportsGet = true)] public string? Search { get; set; }
		[BindProperty(SupportsGet = true)] public int Page { get; set; } = 1;
		public int PageSize { get; set; } = 10;

		public int TotalCount { get; set; }
		public int TotalPages { get; set; }

		public async Task<IActionResult> OnGetAsync()
		{
			var userRole = User.FindFirst(ClaimTypes.Role)?.Value;
			if (userRole != "3")
			{
				TempData["Error"] = "B?n không có quy?n truy c?p trang này.";
				return RedirectToPage("/Error");
			}

			var client = _httpClientFactory.CreateClient();
			var baseUrl = _configuration["ApiSettings:BaseUrl"];

			var queryParams = new List<string>();
			if (!string.IsNullOrWhiteSpace(Search)) queryParams.Add($"search={Search}");
			queryParams.Add($"page={Page}");
			queryParams.Add($"pageSize={PageSize}");

			var queryString = queryParams.Any() ? "?" + string.Join("&", queryParams) : "";
			var apiUrl = $"{baseUrl}/api/Premium/filter{queryString}";

			var response = await client.GetAsync(apiUrl);

			if (response.IsSuccessStatusCode)
			{
				var json = await response.Content.ReadAsStringAsync();
				var result = JsonSerializer.Deserialize<PremiumListResponse>(json, new JsonSerializerOptions
				{
					PropertyNameCaseInsensitive = true
				});

				if (result != null)
				{
					Premiums = result.Items;
					TotalCount = result.TotalCount;
					TotalPages = (int)Math.Ceiling((double)TotalCount / PageSize);
				}
			}
			else
			{
				TempData["Error"] = "Không th? t?i danh sách gói Premium.";
			}

			return Page();
		}

		public class PremiumListResponse
		{
			public List<PremiumViewModel> Items { get; set; } = new();
			public int TotalCount { get; set; }
		}

		public class PremiumViewModel
		{
			public Guid Id { get; set; }
			public string Name { get; set; }
			public string Description { get; set; }
			public decimal Price { get; set; }
			public decimal Discount { get; set; }
			public int ExpiredDate { get; set; }
		}
	}


}
