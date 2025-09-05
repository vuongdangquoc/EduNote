using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text.Json;

namespace PRN231_WebApp.Pages.Admin.ManageModerator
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

		public List<ModeratorViewModel> Moderators { get; set; } = new();

		[BindProperty(SupportsGet = true)] public string? Search { get; set; }
		[BindProperty(SupportsGet = true)] public bool? IsActive { get; set; }
		[BindProperty(SupportsGet = true)] public int Page { get; set; } = 1;
		public int PageSize { get; set; } = 10;

		public int TotalCount { get; set; }
		public int TotalPages { get; set; }

		public async Task<IActionResult> OnGetAsync()
		{

			var userRole = User.FindFirst(ClaimTypes.Role)?.Value;
			if (userRole != "3")
			{
				TempData["Error"] = "Bạn không có quyền truy cập trang này.";
				return RedirectToPage("/Error");
			}

			var client = _httpClientFactory.CreateClient();
			var baseUrl = _configuration["ApiSettings:BaseUrl"];

			// ✅ Build query string
			var queryParams = new List<string>();
			if (!string.IsNullOrWhiteSpace(Search)) queryParams.Add($"search={Search}");
			if (IsActive.HasValue) queryParams.Add($"isActive={IsActive}");
			queryParams.Add($"page={Page}");
			queryParams.Add($"pageSize={PageSize}");

			var queryString = queryParams.Any() ? "?" + string.Join("&", queryParams) : "";
			var apiUrl = $"{baseUrl}/api/ModeratorManage/filter{queryString}";

			var response = await client.GetAsync(apiUrl);

			if (response.IsSuccessStatusCode)
			{
				var json = await response.Content.ReadAsStringAsync();
				var result = JsonSerializer.Deserialize<ModeratorListResponse>(json, new JsonSerializerOptions
				{
					PropertyNameCaseInsensitive = true
				});

				if (result != null)
				{
					Moderators = result.Items;
					TotalCount = result.TotalCount;
					TotalPages = (int)Math.Ceiling((double)TotalCount / PageSize);
				}
			}
			else
			{
				TempData["Error"] = "Không thể tải danh sách moderator.";
			}

			return Page();
		}

		public class ModeratorListResponse
		{
			public List<ModeratorViewModel> Items { get; set; } = new();
			public int TotalCount { get; set; }
		}

		public class ModeratorViewModel
		{
			public Guid Id { get; set; }
			public string Username { get; set; }
			public string Email { get; set; }
			public bool IsActive { get; set; }
			public DateTime CreatedAt { get; set; }
		}
	}

}
