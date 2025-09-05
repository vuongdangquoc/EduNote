using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace PRN231_WebApp.Pages.User
{
    public class EditAccountModel : PageModel
    {
        private readonly IHttpClientFactory _f;
        private readonly IConfiguration _cfg;
        public EditAccountModel(IHttpClientFactory f, IConfiguration c) { _f = f; _cfg = c; }

        /* Bind */
        [BindProperty] public string Email { get; set; }
        [BindProperty] public string? BankAccount { get; set; }
        [BindProperty] public string? BankNumber { get; set; }
        [BindProperty] public string? CurrentPwd { get; set; }
        [BindProperty] public string? NewPwd { get; set; }
        [BindProperty] public string? ConfirmNewPwd { get; set; }
        [BindProperty] public bool HasPassword { get; set; }

        public string? Message { get; set; }
        public string? Error { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            if (!User.Identity?.IsAuthenticated ?? true)
            {
                return RedirectToPage("/Login");
            }
            Email = HttpContext.Session.GetString("Email");
            BankAccount = HttpContext.Session.GetString("BankAccount");
            BankNumber = HttpContext.Session.GetString("BankNumber");
            var hasPasswordStr = HttpContext.Session.GetString("HasPassword");
            HasPassword = hasPasswordStr == "True";

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            /* 1. Kiểm tra mật khẩu mới khớp */
            if (NewPwd != ConfirmNewPwd)
            {
                Error = "Mật khẩu mới không khớp.";
                return Page();
            }

            /* 2. Chuẩn bị DTO gửi API */
            var id = HttpContext.Session.GetString("UserId");
            var dto = new
            {
                Id = id,
                NewEmail = Email,
                CurrentPassword = CurrentPwd,
                NewPassword = NewPwd,
                BankAccount,
                BankNumber,
                HasPassword = HasPassword
            };

            var apiUrl = $"{_cfg["ApiSettings:BaseUrl"]}/api/AppUser/profile";
            var resp = await _f.CreateClient().PutAsJsonAsync(apiUrl, dto);
            if (!resp.IsSuccessStatusCode)
            {
                Error = await resp.Content.ReadAsStringAsync();
                return Page();
            }

            /* 5. Chuyển về Login với thông báo */
            TempData["InfoMessage"] = "Cập nhật thành công. Vui lòng đăng nhập lại.";
            if(NewPwd != null && ConfirmNewPwd != null)
            {
                await HttpContext.SignOutAsync();        // xoá cookie auth
                HttpContext.Session.SetString("HasPassword", "True");
                HttpContext.Session.Clear();             // xoá toàn bộ session
                return RedirectToPage("/Login");
            }
            return RedirectToPage("/User/account");
        }

    }

}
