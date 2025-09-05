using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http;
using System.Text.Json;
using System.Text;
using PRN231_WebApp.DTOs;
using System.Diagnostics;
using PRN231_WebApp.DTOs.AppUser;

namespace PRN231_WebApp.Pages.Admin.ManageRequest
{
    public class IndexModel : PageModel
    {
        private readonly IHttpClientFactory _factory;
        private readonly IConfiguration _config;

        public IndexModel(IHttpClientFactory factory, IConfiguration configuration)
        {
            _factory = factory;
            _config = configuration;
        }

        public List<WithdrawalRequestDTO> Requests { get; set; } = new List<WithdrawalRequestDTO>();
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public int TotalCount { get; set; }
        [TempData]
        public string Error { get; set; }

        public async Task OnGetAsync(int page = 1)
        {
            var client = _factory.CreateClient("ApiClient");
            var apiUrl = $"{_config["ApiSettings:BaseUrl"]}/api/AppUser/pending-withdrawals?page={page}&pageSize={PageSize}";

            var token = Request.Cookies["AccessToken"];
            if (string.IsNullOrEmpty(token))
            {
                Error = "Hết phiên đăng nhập.";
                Debug.WriteLine("Token is missing or empty in OnGetAsync.");
                return;
            }

            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            Debug.WriteLine($"Calling API: {apiUrl} with token: {token.Substring(0, Math.Min(20, token.Length))}...");

            var response = await client.GetAsync(apiUrl);

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                Debug.WriteLine($"API Response: {json}");
                var result = JsonSerializer.Deserialize<PaginatedResultDTO<WithdrawalRequestDTO>>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                Requests = result.Items ?? new List<WithdrawalRequestDTO>();
                Page = result.Page;
                PageSize = result.PageSize;
                TotalCount = result.TotalCount;
                Debug.WriteLine($"Loaded {Requests.Count} requests, Page: {Page}, TotalCount: {TotalCount}");
            }
            else
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                Error = $"Không thể tải danh sách yêu cầu rút tiền: {errorContent}";
                Debug.WriteLine($"API Error: {response.StatusCode} - {errorContent}");
            }
        }

        public async Task<IActionResult> OnPostApproveAsync(Guid id)
        {
            var client = _factory.CreateClient("ApiClient");
            var apiUrl = $"{_config["ApiSettings:BaseUrl"]}/api/AppUser/approve-withdrawal";
            var requestData = new { UserId = id };
            var jsonContent = JsonSerializer.Serialize(requestData);
            var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

            var token = Request.Cookies["AccessToken"];
            if (string.IsNullOrEmpty(token))
            {
                Error = "Hết phiên đăng nhập.";
                Debug.WriteLine("Token is missing or empty in OnPostApproveAsync.");
                return RedirectToPage("/Login", new { errorMessage = "Hết phiên đăng nhập." });
            }

            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            Debug.WriteLine($"Calling API: {apiUrl} with UserId: {id}");

            var response = await client.PostAsync(apiUrl, content);

            if (response.IsSuccessStatusCode)
            {
                Debug.WriteLine("Approval successful.");
                return RedirectToPage("Index", new { page = Page });
            }
            else
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                Error = $"Không thể duyệt yêu cầu rút tiền: {errorContent}";
                Debug.WriteLine($"API Error: {response.StatusCode} - {errorContent}");
                return RedirectToPage("Index", new { page = Page });
            }
        }

        public async Task<IActionResult> OnPostApproveAllAsync()
        {
            var client = _factory.CreateClient("ApiClient");
            var apiUrl = $"{_config["ApiSettings:BaseUrl"]}/api/AppUser/pending-withdrawals?page=1&pageSize={int.MaxValue}";

            var token = Request.Cookies["AccessToken"];
            if (string.IsNullOrEmpty(token))
            {
                Error = "Hết phiên đăng nhập.";
                Debug.WriteLine("Token is missing or empty in OnPostApproveAllAsync.");
                return RedirectToPage("/Login", new { errorMessage = "Hết phiên đăng nhập." });
            }

            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            Debug.WriteLine($"Calling API to fetch requests: {apiUrl}");

            // Gọi API để lấy danh sách yêu cầu mới nhất
            var response = await client.GetAsync(apiUrl);
            List<Guid> userIds = new List<Guid>();

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                Debug.WriteLine($"API Response (pending-withdrawals): {json}");
                var result = JsonSerializer.Deserialize<PaginatedResultDTO<WithdrawalRequestDTO>>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                Requests = result.Items ?? new List<WithdrawalRequestDTO>();
                userIds = Requests.Select(r => r.Id).ToList();
            }
            else
            {
                return RedirectToPage("Index", new { page = Page });
            }

            if (!userIds.Any())
            {
                return RedirectToPage("Index", new { page = Page });
            }

            // Gửi yêu cầu duyệt tất cả
            var approveUrl = $"{_config["ApiSettings:BaseUrl"]}/api/AppUser/approve-withdrawals";
            var requestData = new ApproveWithdrawalsRequestDTO { UserIds = userIds };
            var jsonContent = JsonSerializer.Serialize(requestData);
            var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

            var approveResponse = await client.PostAsync(approveUrl, content);

            if (approveResponse.IsSuccessStatusCode)
            {
                return RedirectToPage("Index", new { page = 1 });
            }
            else
            {
                var errorContent = await approveResponse.Content.ReadAsStringAsync();
                return RedirectToPage("Index", new { page = Page });
            }
        }

        public async Task<IActionResult> OnPostExportExcelAsync()
        {
            var client = _factory.CreateClient("ApiClient");
            var apiUrl = $"{_config["ApiSettings:BaseUrl"]}/api/AppUser/export-excel";
            var requestData = new ExportWithdrawalsRequestDTO { Page = 1, PageSize = int.MaxValue };
            var jsonContent = JsonSerializer.Serialize(requestData);
            var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

            var token = Request.Cookies["AccessToken"];
            if (string.IsNullOrEmpty(token))
            {
                Error = "Hết phiên đăng nhập.";
                Debug.WriteLine("Token is missing or empty in OnPostExportExcelAsync.");
                return RedirectToPage("/Login", new { errorMessage = "Hết phiên đăng nhập." });
            }

            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            Debug.WriteLine($"Calling API: {apiUrl}");

            var response = await client.PostAsync(apiUrl, content);

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                Error = $"Không thể xuất danh sách yêu cầu rút tiền ra Excel: {errorContent}";
                Debug.WriteLine($"API Error: {response.StatusCode} - {errorContent}");
                return RedirectToPage("Index", new { page = Page });
            }

            var stream = await response.Content.ReadAsStreamAsync();
            string excelName = $"PendingWithdrawals_{DateTime.Now:yyyyMMddHHmmss}.xlsx";
            Debug.WriteLine($"Exporting file: {excelName}");
            return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", excelName);
        }
    }

    public class ApproveWithdrawalsRequestDTO
    {
        public List<Guid> UserIds { get; set; }
    }

    public class ExportWithdrawalsRequestDTO
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = int.MaxValue;
    }
}