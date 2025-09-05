using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace PRN231_WebApp.Pages.Admin.ManagePayment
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

		[BindProperty(SupportsGet = true)]
		public Guid Id { get; set; }

		public PaymentDto? Payment { get; set; }

		public async Task<IActionResult> OnGetAsync(Guid id)
		{
			Id = id;

			var client = _httpClientFactory.CreateClient();
			var apiUrl = $"{_configuration["ApiSettings:BaseUrl"]}/api/payment/{id}";

			var response = await client.GetAsync(apiUrl);

			if (!response.IsSuccessStatusCode)
				return NotFound();

			Payment = await response.Content.ReadFromJsonAsync<PaymentDto>();

			if (Payment == null)
				return NotFound();

			return Page();
		}
	}

	public class PaymentDetailsDto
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
