using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace PRN231_WebApp.Pages
{
    public class ErrorModel : PageModel
    {
        [BindProperty(SupportsGet = true)]
        public string? ErrorMessage { get; set; }
        public void OnGet()
        {
            if (string.IsNullOrEmpty(ErrorMessage))
            {
                ErrorMessage = "Đã xảy ra lỗi không xác định.";
            }
        }
    }
}
