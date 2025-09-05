using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Headers;
using System.Text.Json;

namespace PRN231_WebApp.Pages.User
{
	public class UserTransactionModel : PageModel
	{
		private readonly IHttpClientFactory _httpClientFactory;
		private readonly IConfiguration _configuration;

		public UserTransactionModel(IHttpClientFactory httpClientFactory, IConfiguration configuration)
		{
			_httpClientFactory = httpClientFactory;
			_configuration = configuration;
		}

		public List<DepositDTO> Deposits { get; set; } = new();
		public List<WithdrawalDTO> Withdrawals { get; set; } = new();

		public async Task<IActionResult> OnGet()
		{
			var token = Request.Cookies["AccessToken"];
			if (string.IsNullOrEmpty(token))
				return RedirectToPage("/Login");

			var client = _httpClientFactory.CreateClient();
			client.BaseAddress = new Uri(_configuration["ApiSettings:BaseUrl"]);
			client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

			// Call Deposit API
			var depositRes = await client.GetAsync("/api/UserTransaction/deposits");
			if (depositRes.IsSuccessStatusCode)
			{
				var depositJson = await depositRes.Content.ReadAsStringAsync();
				var depositData = JsonSerializer.Deserialize<TransactionDepositResponse>(depositJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
				Deposits = depositData?.Deposits ?? new List<DepositDTO>();
			}

			// Call Withdrawal API
			var withdrawRes = await client.GetAsync("/api/UserTransaction/withdrawals");
			if (withdrawRes.IsSuccessStatusCode)
			{
				var withdrawJson = await withdrawRes.Content.ReadAsStringAsync();
				var withdrawData = JsonSerializer.Deserialize<TransactionWithdrawalResponse>(withdrawJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
				Withdrawals = withdrawData?.Withdrawals ?? new List<WithdrawalDTO>();
			}

			return Page();
		}
	}

	// DTOs phù h?p v?i API
	public class TransactionDepositResponse
	{
		public int Total { get; set; }
		public List<DepositDTO> Deposits { get; set; } = new();
	}

	public class DepositDTO
	{
		public Guid Id { get; set; }
		public decimal Amount { get; set; }
		public int Status { get; set; }
		public DateTime CreatedAt { get; set; }
		public string RedirectUrl { get; set; }
	}

	public class TransactionWithdrawalResponse
	{
		public int Total { get; set; }
		public List<WithdrawalDTO> Withdrawals { get; set; } = new();
	}

	public class WithdrawalDTO
	{
		public Guid Id { get; set; }
		public decimal Amount { get; set; }
		public DateTime CreatedAt { get; set; }
	}
}
