using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.Json;

namespace PRN231_WebApp.Pages.Admin.ManageSystemError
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

		public List<SystemErrorViewModel> Reports { get; set; } = new();

		[BindProperty(SupportsGet = true)] public string? Search { get; set; }
		[BindProperty(SupportsGet = true)] public int? Status { get; set; }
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

			var queryParams = new List<string>();
			if (!string.IsNullOrWhiteSpace(Search)) queryParams.Add($"search={Search}");
			if (Status.HasValue)
				queryParams.Add($"status={Status.Value}");

			queryParams.Add($"page={Page}");
			queryParams.Add($"pageSize={PageSize}");

			var queryString = queryParams.Any() ? "?" + string.Join("&", queryParams) : "";
			var apiUrl = $"{baseUrl}/api/Report/filter{queryString}";

			var response = await client.GetAsync(apiUrl);

			if (response.IsSuccessStatusCode)
			{
				var json = await response.Content.ReadAsStringAsync();
				var result = JsonSerializer.Deserialize<SystemErrorListResponse>(json, new JsonSerializerOptions
				{
					PropertyNameCaseInsensitive = true
				});

				if (result != null)
				{
					Reports = result.Items;
					TotalCount = result.TotalCount;
					TotalPages = (int)Math.Ceiling((double)TotalCount / PageSize);
				}
			}
			else
			{
				TempData["Error"] = "Không th? t?i danh sách báo cáo SystemError.";
			}

			return Page();
		}

		public class SystemErrorListResponse
		{
			public List<SystemErrorViewModel> Items { get; set; } = new();
			public int TotalCount { get; set; }
		}

		public class SystemErrorViewModel
		{
			public Guid Id { get; set; }
			public string UserName { get; set; }
			public Guid? ModeratorId { get; set; }     // ?? gán khi update
			public string? ModeratorName { get; set; }
			public string Description { get; set; }
			public int StatusCode { get; set; }
			public string? ModeratorNote { get; set; }
			public DateTime CreatedAt { get; set; }
			public DateTime? UpdateAt { get; set; }
		}
		
	}


}
