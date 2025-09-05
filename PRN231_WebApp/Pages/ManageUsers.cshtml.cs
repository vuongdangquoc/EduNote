using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PRN231_WebApp.DTOs.AppUser;
using System.Security.Claims;
using System.Text.Json;

namespace PRN231_WebApp.Pages
{
    [Authorize(Roles = "Moderator,Admin")]
    public class ManageUsersModel : PageModel
    {
        private readonly IConfiguration _configuration;
        public ManageUsersModel(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public List<ManageUsersDTO> Users { get; set; } = new();
        public async Task<IActionResult> OnGetAsync()
        {
            Console.WriteLine(User.FindFirst(ClaimTypes.Role)?.Value ?? "No Role");

            using var client = new HttpClient();
            string apiUrl = $"{_configuration["ApiSettings:BaseUrl"]}/api/AppUser/GetAllUsers";
            client.BaseAddress = new Uri(apiUrl);
            var response = await client.GetAsync("");
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
            };
            if (response.IsSuccessStatusCode)
            {
                string data = await response.Content.ReadAsStringAsync();
                List<ManageUsersDTO> list = JsonSerializer.Deserialize<List<ManageUsersDTO>>(data, options) ?? [];
                Users = list;

                return Page();
            }
            else
            {
                return NotFound();
            }
        }

        public async Task<IActionResult> OnPostAsync(Guid userId, bool status)
        {
            using var client = new HttpClient();
            string apiUrl = $"{_configuration["ApiSettings:BaseUrl"]}/api/AppUser/UpdateStatus";
            client.BaseAddress = new Uri(apiUrl);
            UpdateStatusDTO dto = new UpdateStatusDTO
            {
                Id = userId,
                Status = status,
            };
            var response = await client.PostAsJsonAsync("", dto);
            if (response.IsSuccessStatusCode)
            {
                TempData["IsSuccess"] = true;
                TempData["Msg"] = "Cập nhật trạng thái thành công";
            }
            else
            {
                TempData["IsSuccess"] = false;
                TempData["Msg"] = "Cập nhật trạng thái thất bại.";
            }
            return RedirectToPage("ManageUsers");
        }
    }
}
