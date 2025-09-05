using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;
using System.Text.Json;

namespace PRN231_WebApp.Pages.Auth
{
    public class GoogleCallbackModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;

        public GoogleCallbackModel(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        public async Task<IActionResult> OnGet()
        {
            try
            {
                var result = await HttpContext.AuthenticateAsync();
                if (result == null || !result.Succeeded)
                {
                    var errorMessagea = "Đăng nhập Google thất bại.";
                    if (result?.Failure != null)
                    {
                        errorMessagea = $"Đăng nhập Google thất bại: {result.Failure.Message}";
                        Console.WriteLine($"Authentication failed: {result.Failure.Message}");
                        Console.WriteLine($"Exception details: {result.Failure}");
                    }
                    else
                    {
                        Console.WriteLine("Authentication result is null or failed: No further details available.");
                    }
                    return RedirectToPage("/Login", new { ErrorMessage = errorMessagea });
                }

                var email = result.Principal?.FindFirst(ClaimTypes.Email)?.Value;
                var name = result.Principal?.FindFirst(ClaimTypes.Name)?.Value;

                if (string.IsNullOrEmpty(email))
                {
                    Console.WriteLine($"Email is null or empty. Principal: {result.Principal?.Identity?.Name}");
                    return RedirectToPage("/Login", new { ErrorMessage = "Không lấy được email từ Google." });
                }

                Console.WriteLine($"Authenticated - Email: {email}, Name: {name}");

                var httpClient = _httpClientFactory.CreateClient();
                var baseUrl = _configuration["ApiBaseUrl"];
                if (string.IsNullOrEmpty(baseUrl))
                {
                    Console.WriteLine("ApiBaseUrl is null or empty in configuration.");
                    return RedirectToPage("/Login", new { ErrorMessage = "Cấu hình API không hợp lệ." });
                }

                var response = await httpClient.PostAsJsonAsync($"{baseUrl}/api/AppUser/google-login", new
                {
                    Email = email,
                    Name = name ?? "Unknown"
                });

                if (response == null)
                {
                    Console.WriteLine("HTTP response is null.");
                    return RedirectToPage("/Login", new { ErrorMessage = "Không nhận được phản hồi từ API." });
                }

                if (response.IsSuccessStatusCode)
                {
                    Console.WriteLine("API call successful.");
                    return RedirectToPage("/Index");
                }

                var errorContent = await response.Content.ReadAsStringAsync();
                var errorMessage = "Lỗi khi gọi API đăng nhập Google.";
                try
                {
                    var errorJson = JsonSerializer.Deserialize<JsonElement>(errorContent);
                    errorMessage = errorJson.GetProperty("message").GetString() ?? errorMessage;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error parsing API response: {ex.Message}");
                }

                Console.WriteLine($"API call failed: {errorMessage}");
                return RedirectToPage("/Login", new { ErrorMessage = errorMessage });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error in OnGet: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                return RedirectToPage("/Login", new { ErrorMessage = "Đã xảy ra lỗi không mong muốn khi đăng nhập Google." });
            }
        }
    }
}