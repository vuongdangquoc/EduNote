using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Mvc;
using PRN231_WebApp.Pages;
using System.Security.Claims;
using System.Text.Json;
using System.Text;
using System.Text.Json.Serialization;

namespace PRN231_WebApp.Controllers
{
    [Route("google-login")]
    public class GoogleLoginController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public GoogleLoginController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }
        [HttpGet("")]
        public IActionResult Login()
        {
            var redirectUrl = Url.Action("Callback", "GoogleLogin");
            var properties = new AuthenticationProperties { RedirectUri = redirectUrl };

            Console.WriteLine($"➡ Redirecting to Google with callback URL: {redirectUrl}");
            return Challenge(properties, GoogleDefaults.AuthenticationScheme);
        }

        [HttpGet("callback")]
        public async Task<IActionResult> Callback()
        {
            var result = await HttpContext.AuthenticateAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            if (!result.Succeeded || result.Principal == null)
            {
                return Redirect("/Login?errorMessage=Google login failed.");
            }

            var claimsPrincipal = result.Principal;
            var email = claimsPrincipal.FindFirstValue(ClaimTypes.Email);
            var name = claimsPrincipal.FindFirstValue(ClaimTypes.Name);
            var username = email.Split('@')[0];

            if (string.IsNullOrEmpty(email))
            {
                return Redirect("/Login?errorMessage=Không lấy được email từ Google.");
            }

            var client = _httpClientFactory.CreateClient("ApiClient");

            var response = await client.PostAsJsonAsync("/api/AppUser/google-login", new
            {
                Email = email,
                Name = username
            });



            if (!response.IsSuccessStatusCode)
            {
                return Redirect("/Login?errorMessage=Đăng nhập Google thất bại.");
            }

            var content = await response.Content.ReadAsStringAsync();
            var data = JsonSerializer.Deserialize<GoogleLoginResponse>(content, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            HttpContext.Session.SetString("Username", data.User.Username);
            HttpContext.Session.SetString("UserId", data.User.Id);
            HttpContext.Session.SetString("Email", data.User.Email);
            HttpContext.Session.SetString("Role", data.User.Role.ToString());
            HttpContext.Session.SetString("HasPassword", data.User.HasPassword.ToString());
            if (!string.IsNullOrEmpty(data.User.BankAccount))
            {
                HttpContext.Session.SetString("BankAccount", data.User.BankAccount);
            }

            if (!string.IsNullOrEmpty(data.User.BankNumber))
            {
                HttpContext.Session.SetString("BankNumber", data.User.BankNumber);
            }
            Response.Cookies.Append("AccessToken", data.AccessToken,
                    new CookieOptions
                    {
                        HttpOnly = true,
                        Secure = true,
                        SameSite = SameSiteMode.Lax,
                        Expires = DateTimeOffset.UtcNow.AddMinutes(15)
                    });

            Response.Cookies.Append("RefreshToken", data.RefreshToken,
                new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.Strict,
                    Expires = DateTimeOffset.UtcNow.AddDays(14)
                });

            string role = "User";
            switch (data.User.Role)
            {
                case 1:
                    role = "User";
                    break;
                case 2:
                    role = "Moderator";
                    break;
                case 3:
                    role = "Admin";
                    break;
            }

            // Tạo Claims để login vào hệ thống
            var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, data.User.Username),
                    new Claim(ClaimTypes.NameIdentifier, data.User.Id),
                    new Claim(ClaimTypes.Email, data.User.Email),
                    new Claim(ClaimTypes.Role, role)
                };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

            return Redirect("/Index");
        }

        public class GoogleLoginResponse
        {
            public string Message { get; set; }
            public string AccessToken { get; set; }
            public string RefreshToken { get; set; }
            public GoogleUserDto User { get; set; }
        }

        public class GoogleUserDto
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
