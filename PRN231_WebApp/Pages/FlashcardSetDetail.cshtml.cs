using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Text.Json;

namespace PRN231_WebApp.Pages
{
    public class FlashcardSetDetailModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;

        public FlashcardSetDetailModel(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        /// <summary>
        /// ID của bộ flashcard, được binding từ query string (?id=...)
        /// </summary>
        [BindProperty(SupportsGet = true)]
        public Guid Id { get; set; }

        /// <summary>
        /// Dữ liệu của bộ flashcard
        /// </summary>
        public FlashcardSetDto? FlashcardSet { get; set; }

        /// <summary>
        /// Gọi API để lấy thông tin bộ flashcard theo ID
        /// </summary>
        public async Task<IActionResult> OnGetAsync()
        {
            var client = _httpClientFactory.CreateClient("ApiClient");
            var apiUrl = $"{_configuration["ApiSettings:BaseUrl"]}/api/Flashcard/get-by-setId?id={Id}";

            var response = await client.GetAsync(apiUrl);

            if (!response.IsSuccessStatusCode)
            {
                return NotFound("Không tìm thấy bộ flashcard.");
            }

            var apiResult = await response.Content.ReadFromJsonAsync<ApiResponse<FlashcardSetDto>>();
            if (apiResult == null || !apiResult.Status || apiResult.Data == null)
            {
                return NotFound("Dữ liệu không hợp lệ.");
            }

            FlashcardSet = apiResult.Data;
            return Page();
        }

        /// <summary>
        /// Gửi báo cáo nội dung flashcard (POST từ form báo cáo)
        /// </summary>
        /// <param name="reportReason">Lý do người dùng nhập để báo cáo</param>
        /// <returns>Trang hiện tại, với thông báo lỗi/thành công</returns>
        public async Task<IActionResult> OnPostReportAsync(string reportReason, Guid id)
        {
            var client = _httpClientFactory.CreateClient("ApiClient");
            var apiUrl = $"{_configuration["ApiSettings:BaseUrl"]}/api/Report/ReportContent";

            if (string.IsNullOrWhiteSpace(reportReason))
            {
                ModelState.AddModelError("ReportReason", "Vui lòng nhập lý do báo cáo.");
                return Page();
            }

            var reportRequest = new ReportResponsDto
            {
                TargetId = id,
                ReportType = 1, // 1 = loại báo cáo mặc định (có thể tùy chỉnh thêm enum nếu cần)
                Description = reportReason,
                IsDocument = false // Đây là flashcard, không phải tài liệu
            };

            // ✅ Sửa lỗi: Gửi đúng reportRequest, trước đây gửi nhầm FlashcardSet
            var response = await client.PostAsJsonAsync(apiUrl, reportRequest);

            if (!response.IsSuccessStatusCode)
            {
                try
                {
                    var errorObj = await response.Content.ReadFromJsonAsync<ErrorResponse>();
                    TempData["Error"] = errorObj.Message;
                }
                catch
                {
                    ModelState.AddModelError(string.Empty, "Đã xảy ra lỗi khi gửi báo cáo.");
                }

                return RedirectToPage(new { id }); // Trả về đúng trang theo id
            }


            TempData["Success"] = "Báo cáo đã được gửi. Cảm ơn bạn!";
            return RedirectToPage(new { id });
        }

        /// <summary>
        /// Response model dùng để bọc dữ liệu API trả về
        /// </summary>
        public class ApiResponse<T>
        {
            public bool Status { get; set; }
            public T? Data { get; set; }
        }

        /// <summary>
        /// DTO cho bộ flashcard
        /// </summary>
        public class FlashcardSetDto
        {
            public Guid Id { get; set; }
            public string Title { get; set; } = "";
            public string Description { get; set; } = "";
            public bool IsPublic { get; set; }
            public List<FlashcardDto> Flashcards { get; set; } = new();
        }

        /// <summary>
        /// DTO cho một flashcard (thuộc một bộ)
        /// </summary>
        public class FlashcardDto
        {
            public Guid Id { get; set; }
            public string Term { get; set; } = "";
            public string Definition { get; set; } = "";
        }

        /// <summary>
        /// Model gửi lên khi người dùng báo cáo nội dung
        /// </summary>
        public class ReportResponsDto
        {
            public Guid? TargetId { get; set; }
            public int ReportType { get; set; }
            public string Description { get; set; } = "";
            public bool IsDocument { get; set; }
        }
        public class ErrorResponse
        {
            public bool Status { get; set; }
            public string Message { get; set; } = "";
        }

    }
}
