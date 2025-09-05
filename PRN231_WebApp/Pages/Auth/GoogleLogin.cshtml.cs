using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace PRN231_WebApp.Pages.Auth
{
    public class GoogleLoginModel : PageModel
    {
        public IActionResult OnGet()
        {
            try
            {
                var properties = new AuthenticationProperties { RedirectUri = "/signin-google" };
                Console.WriteLine($"Initiating Google login with RedirectUri: {properties.RedirectUri}");
                return Challenge(properties, GoogleDefaults.AuthenticationScheme);

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error initiating Google login: {ex.Message}");
                return RedirectToPage("/Login", new { ErrorMessage = "Lỗi khi khởi tạo đăng nhập Google." });
            }
        }
    }
}