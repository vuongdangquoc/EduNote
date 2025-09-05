using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PRN231_WebApp.DTOs;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Text.Json;
using System.Threading.Tasks;

namespace PRN231_WebApp.Pages.User
{
    public class RequestModel : PageModel
    {
        private readonly IHttpClientFactory _factory;
        private readonly IConfiguration _config;

        public RequestModel(IHttpClientFactory factory, IConfiguration config)
        {
            _factory = factory;
            _config = config;
        }

        public UserProfileDTO? Profile { get; set; }
        public string? Error { get; set; }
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