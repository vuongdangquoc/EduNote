using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Configuration;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;

namespace PRN231_WebApp.Pages
{
    public class LoginModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;

        public LoginModel(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        [BindProperty]
        public string Username { get; set; }

        [BindProperty]
        public string Password { get; set; }

        public string ErrorMessage { get; set; }

        public void OnGet(string errorMessage = null)
        {
            ErrorMessage = errorMessage;
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var loginRequest = new
            {
                Username = this.Username,
                Password = this.Password
            };

            var json = JsonSerializer.Serialize(loginRequest);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var client = _httpClientFactory.CreateClient("ApiClient");
            var apiBaseUrl = _configuration["ApiSettings:BaseUrl"];
            var response = await client.PostAsync($"{apiBaseUrl}/api/AppUser/login", content);

            if (response.IsSuccessStatusCode)
            {
                var responseContent = await response.Content.ReadAsStringAsync();

                var loginResponse = JsonSerializer.Deserialize<LoginResponse>(responseContent);

                if (loginResponse == null || loginResponse.User == null)
                {
                    ErrorMessage = "Lỗi phản hồi từ server. Không thể đăng nhập.";
                    return Page();
                }

                if (!loginResponse.User.IsEmailConfirmed)
                {
                    ErrorMessage = "Tài khoản chưa được xác nhận email. Vui lòng kiểm tra hộp thư để xác nhận.";
                    return Page();
                }


                // Lưu vào session
                HttpContext.Session.SetString("Username", loginResponse.User.Username);
                HttpContext.Session.SetString("UserId", loginResponse.User.Id.ToString());
                HttpContext.Session.SetString("Email", loginResponse.User.Email);
                HttpContext.Session.SetString("Role", loginResponse.User.Role.ToString());
                HttpContext.Session.SetString("HasPassword", loginResponse.User.HasPassword.ToString());

                // Lưu thêm sesion là người dùng đó đã có mật khẩu hay chưa

                if (!string.IsNullOrEmpty(loginResponse.User.BankAccount))
                {
                    HttpContext.Session.SetString("BankAccount", loginResponse.User.BankAccount);
                }

                if (!string.IsNullOrEmpty(loginResponse.User.BankNumber))
                {
                    HttpContext.Session.SetString("BankNumber", loginResponse.User.BankNumber);
                }

                Response.Cookies.Append(
                    "AccessToken",
                    loginResponse.AccessToken,
                    new CookieOptions
                    {
                        HttpOnly = true,        
                        Secure = true,     
                        SameSite = SameSiteMode.Lax,
                        Expires = DateTimeOffset.UtcNow.AddMinutes(15)
                    });
                
                Response.Cookies.Append("RefreshToken", loginResponse.RefreshToken,
                    new CookieOptions
                    {
                        HttpOnly = true,
                        Secure = true,
                        SameSite = SameSiteMode.Strict,
                        Expires = DateTimeOffset.UtcNow.AddDays(14)
                    });

                // Đăng nhập cookie
                var claims = new[]
                {
                    new Claim(ClaimTypes.Name, loginResponse.User.Username),
                    new Claim(ClaimTypes.NameIdentifier, loginResponse.User.Id.ToString()),
                    new Claim(ClaimTypes.Email, loginResponse.User.Email),
                    new Claim(ClaimTypes.Role, loginResponse.User.Role.ToString())
                };

				var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var principal = new ClaimsPrincipal(identity);
                await HttpContext.SignInAsync(principal);

                if(loginResponse.User.Role.ToString() == "1")
                {
                    return RedirectToPage("/Index");
                }
                else if(loginResponse.User.Role.ToString() == "3")
                {
                    return RedirectToPage("/Admin/Index");

                }
                else
                {
                    return RedirectToPage("/Moderator/Index");
                }
            }
            else
            {
                ErrorMessage = "Tên đăng nhập hoặc mật khẩu không chính xác.";
                return Page();
            }
        }

        private class LoginResponse
        {
            [JsonPropertyName("message")]
            public string Message { get; set; }

            [JsonPropertyName("user")]
            public UserInfo User { get; set; }

            [JsonPropertyName("accessToken")]
            public string AccessToken { get; set; }
            [JsonPropertyName("refreshToken")]
            public string RefreshToken { get; set; }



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
            [JsonPropertyName("bankAccount")]
            public string? BankAccount { get; set; }
            [JsonPropertyName("bankNumber")]
            public string? BankNumber { get; set; }
            [JsonPropertyName("hasPassword")]
            public bool HasPassword { get; set; }

        }
    }
}
