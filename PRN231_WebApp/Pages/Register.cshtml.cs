using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Configuration;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using PRN231_WebApp.DTOs;

namespace PRN231_WebApp.Pages
{
    public class RegisterModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;

        public RegisterModel(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        [BindProperty]
        public RegisterRequestDTO RegisterRequest { get; set; }

        public string ErrorMessage { get; set; }

        public void OnGet(string errorMessage = null)
        {
            ErrorMessage = errorMessage;
            RegisterRequest = new RegisterRequestDTO();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                ErrorMessage = "Vui lòng kiểm tra lại thông tin nhập vào.";
                return Page();
            }

            var json = JsonSerializer.Serialize(RegisterRequest);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var client = _httpClientFactory.CreateClient();
            var apiBaseUrl = _configuration["ApiSettings:BaseUrl"];
            if (string.IsNullOrEmpty(apiBaseUrl))
            {
                ErrorMessage = "Lỗi cấu hình API.";
                return Page();
            }

            try
            {
                var response = await client.PostAsync($"{apiBaseUrl}/api/AppUser/register", content);

                if (response.IsSuccessStatusCode)
                {
                    var responseContent = await response.Content.ReadAsStringAsync();
                    try
                    {
                        var registerResponse = JsonSerializer.Deserialize<RegisterResponse>(responseContent);

                        if (registerResponse?.User == null)
                        {
                            ErrorMessage = "Lỗi phản hồi từ server. Không thể đăng ký.";
                            return Page();
                        }

                        // Nếu chưa xác nhận email thì không đăng nhập
                        if (!registerResponse.User.IsEmailConfirmed)
                        {
                            ErrorMessage = "Bạn đã đăng ký thành công. Vui lòng kiểm tra email để xác nhận tài khoản trước khi đăng nhập.";
                            return Page();
                        }

                        // Lưu thông tin người dùng vào session
                        HttpContext.Session.SetString("Username", registerResponse.User.Username ?? "Unknown");
                        HttpContext.Session.SetString("UserId", registerResponse.User.Id.ToString() ?? "0");
                        HttpContext.Session.SetString("Email", registerResponse.User.Email ?? "");
                        HttpContext.Session.SetString("Role", registerResponse.User.Role.ToString() ?? "User");

                        // Đăng nhập bằng cookie authentication
                        var claims = new[]
                        {
                            new Claim(ClaimTypes.Name, registerResponse.User.Username ?? "Unknown"),
                            new Claim(ClaimTypes.NameIdentifier, registerResponse.User.Id.ToString() ?? "0"),
                            new Claim(ClaimTypes.Email, registerResponse.User.Email ?? ""),
                            new Claim(ClaimTypes.Role, registerResponse.User.Role.ToString() ?? "User")
                        };
                        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                        var principal = new ClaimsPrincipal(identity);
                        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

                        return RedirectToPage("/Index");
                    }
                    catch (JsonException ex)
                    {
                        ErrorMessage = $"Lỗi giải mã JSON từ phản hồi thành công: {ex.Message}. Nội dung phản hồi: {responseContent}";
                        return Page();
                    }
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    // Ghi log phản hồi để debug
                    Console.WriteLine($"Phản hồi lỗi từ API: {errorContent}");

                    // Xử lý theo mã trạng thái HTTP
                    switch ((int)response.StatusCode)
                    {
                        case 400:
                            ErrorMessage = "Dữ liệu gửi lên không hợp lệ.";
                            break;
                        case 409:
                            ErrorMessage = "Tên người dùng hoặc email đã tồn tại.";
                            break;
                        case 500:
                            ErrorMessage = "Lỗi server. Vui lòng thử lại sau.";
                            break;
                        default:
                            ErrorMessage = $"Lỗi API không xác định: {errorContent}";
                            break;
                    }

                    // Kiểm tra xem phản hồi có phải JSON không
                    if (!string.IsNullOrEmpty(errorContent) && errorContent.TrimStart().StartsWith("{"))
                    {
                        try
                        {
                            var errorResponse = JsonSerializer.Deserialize<ErrorResponse>(errorContent);
                            ErrorMessage = errorResponse?.Message ?? ErrorMessage;
                        }
                        catch (JsonException ex)
                        {
                            ErrorMessage = $"Lỗi giải mã JSON: {ex.Message}. Nội dung phản hồi: {errorContent}";
                        }
                    }

                    return Page();
                }
            }
            catch (HttpRequestException ex)
            {
                ErrorMessage = $"Lỗi kết nối tới API: {ex.Message}";
                return Page();
            }
        }

        public IActionResult OnGetGoogle()
        {
            var redirectUrl = Url.Page("/GoogleCallback");
            var properties = new AuthenticationProperties { RedirectUri = redirectUrl };
            return new ChallengeResult("Google", properties);
        }

        private class RegisterResponse
        {
            [JsonPropertyName("message")]
            public string Message { get; set; }

            [JsonPropertyName("user")]
            public UserInfo User { get; set; }

        }

        private class UserInfo
        {
            [JsonPropertyName("id")]
            public string Id { get; set; }

            [JsonPropertyName("username")]
            public string Username { get; set; }

            [JsonPropertyName("email")]
            public string Email { get; set; }

            [JsonPropertyName("role")]
            public int Role { get; set; }

            [JsonPropertyName("isEmailConfirmed")]
            public bool IsEmailConfirmed { get; set; }
        }

        private class ErrorResponse
        {
            [JsonPropertyName("message")]
            public string Message { get; set; }
        }
    }
}