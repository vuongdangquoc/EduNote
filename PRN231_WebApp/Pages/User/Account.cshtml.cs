using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PRN231_WebApp.DTOs;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Text.Json;

namespace PRN231_WebApp.Pages.User
{
    public class AccountModel : PageModel
    {
        private readonly IHttpClientFactory _factory;
        private readonly IConfiguration _config;

        public AccountModel(IHttpClientFactory factory, IConfiguration config)
        {
            _factory = factory;
            _config = config;
        }

        public UserProfileDTO? Profile { get; set; }
        public string? Error { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            var userId = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userId))
                return RedirectToPage("/Login", new { errorMessage = "Hết phiên đăng nhập." });

            // 1. Lấy userID token
            var token = Request.Cookies["AccessToken"];
            var handler = new JwtSecurityTokenHandler();
            var jwtToken = handler.ReadJwtToken(token);
            var userIdToken = jwtToken.Claims.FirstOrDefault(c => c.Type == "sub")?.Value;
            if (userIdToken != userId)
            {
                return RedirectToPage("/Error", new { errorMessage = "Không được xem thông tin người này" });
            }

            // 2. Tạo HttpClient đã kèm RefreshTokenHandler
            var client = _factory.CreateClient("ApiClient");

            var apiUrl = $"{_config["ApiSettings:BaseUrl"]}/api/AppUser/profile?id={userId}";
            var resp = await client.GetAsync(apiUrl);

            if (!resp.IsSuccessStatusCode)
            {
                if (resp.StatusCode == HttpStatusCode.Unauthorized)
                    return RedirectToPage("/Login", new { errorMessage = "Hết phiên đăng nhập." });

                Error = "Không lấy được thông tin tài khoản.";
                return Page();
            }

            Profile = await resp.Content.ReadFromJsonAsync<UserProfileDTO>(
                new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return Page();
        }

        //public UserProfileDTO? Profile { get; set; }
        //public string? Error { get; set; }
        public bool IsRequestSuccess { get; set; }

        public async Task<IActionResult> OnPostAsync()
        {
            var userId = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userId))
                return RedirectToPage("/Login", new { errorMessage = "Hết phiên đăng nhập." });

            var client = _factory.CreateClient("ApiClient");
            var apiUrl = $"{_config["ApiSettings:BaseUrl"]}/api/AppUser/UpdateStatusRequest";
            var requestData = new { id = Guid.Parse(userId), isRequest = true };
            var jsonContent = JsonSerializer.Serialize(requestData);
            var content = new StringContent(jsonContent, System.Text.Encoding.UTF8, "application/json");

            var resp = await client.PostAsync(apiUrl, content);

            if (resp.IsSuccessStatusCode)
            {
                IsRequestSuccess = true;
                // Làm mới thông tin Profile
                return RedirectToPage(new { refresh = true });
            }
            else
            {
                Error = "Không thể cập nhật trạng thái yêu cầu.";
                return Page();
            }
        }
    }
}
