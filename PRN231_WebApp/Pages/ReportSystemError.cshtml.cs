using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PRN231_WebApp.DTOs.Report;
using System.Security.Claims;

namespace PRN231_WebApp.Pages
{
    public class ReportSystemErrorModel : PageModel
    {
        private readonly IConfiguration _configuration;
        public ReportSystemErrorModel(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        [BindProperty]
        public ReportRequestDto ReportRequestDto { get; set; } = new ReportRequestDto();

        public IActionResult OnGet()
        {
            if (User.FindFirst(ClaimTypes.NameIdentifier) == null)
            {
                return RedirectToPage("Login");
            }
            else
            {
                ViewData["Report"] = true;
                return Page();
            }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            try
            {
                if (string.IsNullOrEmpty(ReportRequestDto.Description))
                {
                    return Page();
                }
                string userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? Guid.Empty.ToString();
                ReportRequestDto.TargetId = new Guid(userId);

                using var client = new HttpClient();
                string apiUrl = $"{_configuration["ApiSettings:BaseUrl"]}/api/Report/AddSystemReport";
                var response = await client.PostAsJsonAsync(apiUrl, ReportRequestDto);
                if (response.IsSuccessStatusCode)
                {
                    TempData["IsSuccess"] = true;
                    TempData["Msg"] = "Gửi báo cáo thành công. Chúng tôi sẽ cải thiện trong thời gian sớm nhất";
                }
                else
                {
                    TempData["IsSuccess"] = false;
                    TempData["Msg"] = "Gửi báo cáo thất bại.";
                }
                return RedirectToPage("ReportSystemError");
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR CALL API: " + ex.Message);
                TempData["IsSuccess"] = false;
                TempData["Msg"] = "Gửi báo cáo thất bại.";
                return RedirectToPage("ReportSystemError");
            }
        }
    }
}