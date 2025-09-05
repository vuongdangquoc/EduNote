using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Configuration;
using System.Net.Http;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace PRN231_WebApp.Pages
{
    public class ResetPasswordModel : PageModel
    {
        private readonly IHttpClientFactory _factory;
        private readonly IConfiguration _config;

        public ResetPasswordModel(IHttpClientFactory factory, IConfiguration config)
        {
            _factory = factory;
            _config = config;
        }

        // Token đọc từ query
        [BindProperty(SupportsGet = true)]
        public string Token { get; set; } = "";

        /* Mật khẩu mới */
        [BindProperty, Required, DataType(DataType.Password)]
        public string NewPassword { get; set; } = "";

        /* Xác nhận mật khẩu */
        [BindProperty, Required, DataType(DataType.Password), Compare(nameof(NewPassword),
            ErrorMessage = "Mật khẩu xác nhận không khớp.")]
        public string ConfirmPassword { get; set; } = "";

        public string? Message { get; set; }
        public bool Success { get; set; }

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();

            var client = _factory.CreateClient();
            var apiUrl = $"{_config["ApiSettings:BaseUrl"]}/api/AppUser/reset-password";

            var body = new { Token, NewPassword };
            var resp = await client.PostAsJsonAsync(apiUrl, body);

            Success = resp.IsSuccessStatusCode;
            Message = Success
                ? "Đặt lại mật khẩu thành công! Bạn có thể đăng nhập."
                : "Token không hợp lệ hoặc đã hết hạn.";

            return Page();
        }
    }
}
