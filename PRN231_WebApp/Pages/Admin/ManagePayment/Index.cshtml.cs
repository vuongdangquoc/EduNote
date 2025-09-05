using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

namespace PRN231_WebApp.Pages.Admin.ManagePayment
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

		public List<PaymentDto> Payments { get; set; } = new();

		[BindProperty(SupportsGet = true)] public int? Status { get; set; }
		[BindProperty(SupportsGet = true)] public string? Keyword { get; set; }

		[BindProperty(SupportsGet = true)]
		public int PageNumber { get; set; } = 1;
		public int PageSize { get; set; } = 10;
		public int TotalPages { get; set; }
		public int TotalItems { get; set; }

		public async Task<IActionResult> OnGetAsync()
		{
			var userRole = User.FindFirst(ClaimTypes.Role)?.Value;
			if (userRole != "3")
			{
				TempData["Error"] = "B?n không có quy?n truy c?p trang này.";
				return RedirectToPage("/Error");
			}
			var client = _httpClientFactory.CreateClient();

			// ? Build query string
			var queryParams = new List<string>();
			if (Status.HasValue) queryParams.Add($"status={Status}");
			if (!string.IsNullOrWhiteSpace(Keyword)) queryParams.Add($"keyword={Keyword}");
			queryParams.Add($"page={PageNumber}");
			queryParams.Add($"pageSize={PageSize}");

			var queryString = queryParams.Any() ? "?" + string.Join("&", queryParams) : "";
			var apiUrl = $"{_configuration["ApiSettings:BaseUrl"]}/api/payment{queryString}";

			var response = await client.GetAsync(apiUrl);
			if (!response.IsSuccessStatusCode) return Page();

			// ? API tr? v? có meta phân trang
			var result = await response.Content.ReadFromJsonAsync<PaymentApiResponse>();
			if (result != null)
			{
				Payments = result.Data ?? new List<PaymentDto>();
				TotalPages = result.TotalPages;
				TotalItems = result.TotalItems;
			}

			return Page();
		}
	}

	// DTO nh?n t? API
	public class PaymentApiResponse
	{
		public int TotalItems { get; set; }
		public int TotalPages { get; set; }
		public int Page { get; set; }
		public int PageSize { get; set; }
		public List<PaymentDto>? Data { get; set; }
	}

	 public class PaymentDto
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string? UserName { get; set; }
        public Guid? PremiumId { get; set; }
        public string? PremiumName { get; set; }
        public Guid? DocumentId { get; set; }
        public string? DocumentName { get; set; }
        public decimal? PaymentAmount { get; set; }
        public int PaymentType { get; set; }
        public int Status { get; set; }
        public string CreatedAt { get; set; } = string.Empty;
        public string RedirectUrl { get; set; } = string.Empty;
    }
}
