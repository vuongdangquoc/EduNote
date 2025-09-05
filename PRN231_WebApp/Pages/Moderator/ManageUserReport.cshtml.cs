using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PRN231_WebApp.DTOs.Report;
using System.Net;
using System.Security.Claims;
using System.Text.Json;

namespace PRN231_WebApp.Pages.Moderator
{
    [Authorize(Roles = "Moderator")]
    public class ManageUserReportModel : PageModel
    {
        private readonly IConfiguration _configuration;
        public ManageUserReportModel(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public List<ManageUserReportDTO> Reports { get; set; } = new();
        public int UserViolationCount { get; set; }
        public async Task<IActionResult> OnGetAsync()
        {
            using var client = new HttpClient();
            string apiUrl = $"{_configuration["Api:BaseUrl"]}/api/Report/GetContentReports";
            var response = await client.GetAsync(apiUrl);
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
            };
            if (!response.IsSuccessStatusCode)
            {
                return NotFound();
            }
            string data = await response.Content.ReadAsStringAsync();
            List<ManageUserReportDTO> list = JsonSerializer.Deserialize<List<ManageUserReportDTO>>(data, options) ?? [];
            Reports = list;

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(Guid reportId, Guid contentId, bool isDocument, bool removeContent, bool reportViolation, string moderatorNote)
        {
            bool isSuccess = true;
            if (removeContent)
            {
                isSuccess = await RemoveContent(reportId, contentId, isDocument);
            }
            else if (reportViolation)
            {
                isSuccess = await AddReportViolation(reportId, moderatorNote);
            }

            if (isSuccess)
            {
                TempData["IsSuccess"] = true;
                TempData["Msg"] = "Sửa đổi báo cáo thành công";
            }
            else
            {
                TempData["IsSuccess"] = false;
                TempData["Msg"] = "Sửa đổi báo cáo thất bại.";
            }

            return Redirect("ManageUserReport");
        }

        async Task<bool> AddReportViolation(Guid reportId, string moderatorNote)
        {
            using var client = new HttpClient();
            string reportApiUrl = $"{_configuration["Api:BaseUrl"]}/api/Report/{reportId}";
            UpdateReportDto dto = new UpdateReportDto
            {
                ModeratorID = new Guid(User.FindFirst(ClaimTypes.NameIdentifier).Value),
                ModeratorNote = moderatorNote,
                StatusCode = DTOs.Enums.StatusCode.Rejected
            };
            var reportResponse = await client.PutAsJsonAsync(reportApiUrl, dto);
            if (!(reportResponse.StatusCode == HttpStatusCode.NoContent))
            {
                return false;
            }

            string addViolationCountUrl = $"{_configuration["Api:BaseUrl"]}/api/AppUser/IncreaseViolationCount/{reportId}";
            var response = await client.PutAsync(addViolationCountUrl, null);

            return response.IsSuccessStatusCode;
        }

        async Task<bool> RemoveContent(Guid reportId, Guid contentId, bool isDocument)
        {
            using var client = new HttpClient();
            string reportApiUrl = $"{_configuration["Api:BaseUrl"]}/api/Report/{reportId}";
            UpdateReportDto dto = new UpdateReportDto
            {
                ModeratorID = new Guid(User.FindFirst(ClaimTypes.NameIdentifier).Value),
                ModeratorNote = null,
                StatusCode = DTOs.Enums.StatusCode.Approved
            };
            var reportResponse = await client.PutAsJsonAsync(reportApiUrl, dto);
            if (!(reportResponse.StatusCode == HttpStatusCode.NoContent))
            {
                return false;
            }

            if (isDocument)
            {
                string documentApiUrl = $"{_configuration["Api:BaseUrl"]}/api/Documents/DeactivateFromReport/${reportId}";
                var response = await client.PutAsync(documentApiUrl, null);

                return response.IsSuccessStatusCode;
            }
            else
            {
                string flashcardApiUrl = $"{_configuration["Api:BaseUrl"]}/api/Flashcard/DeactivateFromReport/${reportId}";
                var response = await client.PutAsync(flashcardApiUrl, null);

                return response.IsSuccessStatusCode;
            }
        }
    }
}
