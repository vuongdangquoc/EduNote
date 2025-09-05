using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

using PRN231_WebApp.DTOs.Admin;
using System.Net.Http;
using System.Net.Http.Json;
using System.Security.Claims;


namespace PRN231_WebApp.Pages.Moderator
{
    public class IndexModel : PageModel
    {
        private readonly IHttpClientFactory _clientFactory;
        private readonly IConfiguration _configuration;

        public IndexModel(IHttpClientFactory clientFactory, IConfiguration configuration)
        {
            _clientFactory = clientFactory;
            _configuration = configuration;
        }

        [BindProperty(SupportsGet = true)]
        public int? Month { get; set; }

        [BindProperty(SupportsGet = true)]
        public int? Year { get; set; }

        public AdminStatisticDTO? Statistics { get; set; }
        public string? ErrorMessage { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            if (!User.Identity?.IsAuthenticated ?? true)
            {
                return RedirectToPage("/Login");
            }
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            if (role != "2")
            {
                return RedirectToPage("/Error"); // hoặc về Index cũng được
            }
            var client = _clientFactory.CreateClient();
           string baseUrl = _configuration["Api:BaseUrl"]?.TrimEnd('/');

           // Thiết lập tháng/năm mặc định
           int selMonth = Month ?? DateTime.Now.Month;
           int selYear = Year ?? DateTime.Now.Year;

           // Cập nhật để binding đúng
           Month = selMonth;
           Year = selYear;

           // Gọi API thống kê - KHÔNG truyền moderatorId vì moderator không được filter
           string url = $"{baseUrl}/api/admin/statistics?month={selMonth}&year={selYear}";

           try
           {
               Statistics = await client.GetFromJsonAsync<AdminStatisticDTO>(url);
           }
           catch (Exception ex)
           {
               Statistics = null;
               ErrorMessage = $"Không thể tải dữ liệu thống kê: {ex.Message}";
           }

           return Page();
        }
    }
}
