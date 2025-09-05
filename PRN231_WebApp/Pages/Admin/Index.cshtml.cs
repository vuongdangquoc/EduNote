using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

using PRN231_WebApp.DTOs.Admin;
using PRN231_WebApp.DTOs.Moderator;
using System.Net.Http;
using System.Net.Http.Json;
using System.Security.Claims;


namespace PRN231_WebApp.Pages.Admin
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

        [BindProperty(SupportsGet = true)]
        public Guid? ModeratorId { get; set; }

        public List<SelectListItem> ModeratorOptions { get; set; } = new();
        public AdminStatisticDTO? Statistics { get; set; }
        public List<ModActionDto> ModeratorActions => Statistics?.ModeratorActions ?? new();
        public string? ErrorMessage { get; set; }
        public string? SelectedModeratorName { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            if (!User.Identity?.IsAuthenticated ?? true)
            {
                return RedirectToPage("/Login");
            }
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            if (role != "3")
            {
                return RedirectToPage("/Error"); // hoặc về Index cũng được
            }

            var client = _clientFactory.CreateClient();
           string baseUrl = _configuration["Api:BaseUrl"]?.TrimEnd('/');

           // Thiết lập tháng/năm mặc định nếu không có
           int selMonth = Month ?? DateTime.Now.Month;
           int selYear = Year ?? DateTime.Now.Year;

           // Cập nhật lại để binding đúng cho form
           Month = selMonth;
           Year = selYear;

           try
           {
               // 1. Load danh sách moderator cho dropdown
               await LoadModeratorOptionsAsync(client, baseUrl);

               // 2. Load dữ liệu thống kê
               await LoadStatisticsAsync(client, baseUrl, selMonth, selYear);
           }
           catch (Exception ex)
           {
               ErrorMessage = $"Lỗi kết nối hệ thống: {ex.Message}";
               // Fallback cho dropdown nếu lỗi
               ModeratorOptions = new List<SelectListItem>
               {
                   new() { Value = "", Text = "Tất cả moderator", Selected = true }
               };
           }

           return Page();
        }

        private async Task LoadModeratorOptionsAsync(HttpClient client, string baseUrl)
        {
           try
           {
               var moderators = await client.GetFromJsonAsync<List<ModeratorDTO>>($"{baseUrl}/api/admin/moderators");

               // Khởi tạo với option "Tất cả"
               ModeratorOptions = new List<SelectListItem>
               {
                   new() { Value = "", Text = "Tất cả moderator", Selected = (ModeratorId == null) }
               };

               // Thêm các moderator từ API
               if (moderators != null && moderators.Any())
               {
                   foreach (var mod in moderators)
                   {
                       bool isSelected = (ModeratorId == mod.Id);
                       ModeratorOptions.Add(new SelectListItem
                       {
                           Value = mod.Id.ToString(),
                           Text = $"{mod.Username} ({mod.Email})",
                           Selected = isSelected
                       });

                       // Lưu tên moderator được chọn
                       if (isSelected)
                       {
                           SelectedModeratorName = mod.Username;
                       }
                   }
               }
           }
           catch
           {
               // Fallback nếu không lấy được danh sách moderator
               ModeratorOptions = new List<SelectListItem>
               {
                   new() { Value = "", Text = "Tất cả moderator", Selected = true }
               };
           }
        }

        private async Task LoadStatisticsAsync(HttpClient client, string baseUrl, int month, int year)
        {
           string url = $"{baseUrl}/api/admin/statistics?month={month}&year={year}";

           if (ModeratorId is { } mid && mid != Guid.Empty)
           {
               url += $"&moderatorId={mid}";
           }

           try
           {
               Statistics = await client.GetFromJsonAsync<AdminStatisticDTO>(url);
           }
           catch (Exception ex)
           {
               Statistics = null;
               ErrorMessage = $"Không thể tải dữ liệu thống kê: {ex.Message}";
           }
        }
    }
}
