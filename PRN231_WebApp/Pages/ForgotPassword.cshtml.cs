using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace PRN231_WebApp.Pages
{
    public class ForgotPasswordModel : PageModel
    {
        private readonly IHttpClientFactory _factory;
        private readonly IConfiguration _config;
        public string Message { get; set; }
        public ForgotPasswordModel(IHttpClientFactory f, IConfiguration c) { _factory = f; _config = c; }

        [BindProperty, EmailAddress, Required]
        public string Email { get; set; }

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();
            var client = _factory.CreateClient();
            var r = await client.PostAsJsonAsync(
                $"{_config["ApiSettings:BaseUrl"]}/api/AppUser/forgot-password",
                new { Email });
            Message = "Nếu email tồn tại, liên kết khôi phục đã được gửi.";
            return Page();
        }
    }

}
