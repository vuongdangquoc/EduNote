using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Json;

namespace PRN231_WebApp.Pages
{
    public class LogoutModel : PageModel
    {
        private readonly IHttpClientFactory _factory;

        public LogoutModel(IHttpClientFactory factory)
        {
            _factory = factory;
        }

        public async Task<IActionResult> OnGetAsync()
        {
            var refreshToken = Request.Cookies["RefreshToken"];

            if (!string.IsNullOrEmpty(refreshToken))
            {
                var client = _factory.CreateClient("ApiClient");
                await client.PostAsJsonAsync(
                    "/api/AppUser/logout",
                    new { refreshToken } 
                );
            }

            Response.Cookies.Delete("AccessToken");
            Response.Cookies.Delete("RefreshToken");
            Response.Cookies.Delete(".AspNetCore.Session"); 
            Response.Cookies.Delete(".AspNetCore.Cookies");   

            HttpContext.Session.Clear();
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            Response.Headers["Cache-Control"] = "no-cache, no-store";
            return RedirectToPage("/Login");
        }
    }
}
