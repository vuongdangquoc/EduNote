using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace PRN231_WebApp.Pages
{
    /// <summary>
    /// Trân Đình Đưc
    /// Razor Page cho phép người dùng mua các gói Premium.
    /// </summary>
    public class PremiumPurchaseModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public PremiumPurchaseModel(
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration,
            IHttpContextAccessor httpContextAccessor)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
            _httpContextAccessor = httpContextAccessor;
        }

        /// <summary>
        /// Danh sách các gói premium lấy từ API.
        /// </summary>
        public IEnumerable<PremiumPlanResponse> PremiumPlans { get; set; } = Enumerable.Empty<PremiumPlanResponse>();

        /// <summary>
        /// Trạng thái thanh toán từ redirect sau khi trả về.
        /// </summary>
        [BindProperty(SupportsGet = true)]
        public string Status { get; set; }

        /// <summary>
        /// Thông điệp trả về từ redirect sau khi thanh toán.
        /// </summary>
        [BindProperty(SupportsGet = true)]
        public string Message { get; set; }

        /// <summary>
        /// Tải danh sách gói Premium khi trang được truy cập (GET).
        /// </summary>
        public async Task<IActionResult> OnGetAsync()
        {
            var client = _httpClientFactory.CreateClient("ApiClient");
            var apiUrl = $"{GetApiBaseUrl()}/api/Premium";

            try
            {
                var response = await client.GetAsync(apiUrl);

                if (response.IsSuccessStatusCode)
                {
                    PremiumPlans = await response.Content.ReadFromJsonAsync<IEnumerable<PremiumPlanResponse>>();
                }
                else
                {
                    PremiumPlans = Enumerable.Empty<PremiumPlanResponse>();
                    TempData["Error"] = "Không thể tải danh sách gói Premium.";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Lỗi khi gọi API Premium: " + ex.Message;
                PremiumPlans = Enumerable.Empty<PremiumPlanResponse>();
            }

            return Page();
        }

        /// <summary>
        /// Xử lý khi người dùng nhấn nút mua gói Premium.
        /// Gửi request đến API để tạo đơn hàng và hiển thị thông báo.
        /// </summary>
        /// <param name="planId">ID của gói Premium muốn mua.</param>
        /// <param name="planName">Tên của gói Premium.</param>
        /// <returns>Reload lại trang với TempData chứa thông báo kết quả.</returns>
        public async Task<IActionResult> OnPostPurchaseAsync(Guid planId, string planName)
        {
            if (!User.Identity?.IsAuthenticated ?? true)
            {
                return RedirectToPage("/Login");
            }

            var client = _httpClientFactory.CreateClient("ApiClient");

            // Tạo payload gửi lên API
            var paymentPayload = new
            {
                orderId = planId,
                orderType = 1 // Enum: PaymentType.Premium
            };

            var content = new StringContent(
                JsonSerializer.Serialize(paymentPayload),
                Encoding.UTF8,
                "application/json");

            try
            {
                var apiUrl = $"{GetApiBaseUrl()}/api/payment/create";
                var response = await client.PostAsync(apiUrl, content);

                var responseBody = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    var result = JsonSerializer.Deserialize<ApiResponse>(responseBody, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                    if (result?.Status == true)
                    {
                        TempData["Success"] = result.Message ?? "Mua gói Premium thành công.";
                    }
                    else
                    {
                        TempData["Error"] = result?.Message ?? "Giao dịch thất bại.";
                    }
                }
                else
                {
                    var errorResult = JsonSerializer.Deserialize<ApiResponse>(responseBody, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                    TempData["Error"] = errorResult?.Message ?? "Không thể tạo đơn hàng.";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Lỗi khi tạo đơn hàng: " + ex.Message;
            }

            return RedirectToPage();
        }


        /// <summary>
        /// Lấy base URL của API từ appsettings.
        /// </summary>
        private string GetApiBaseUrl() => _configuration["ApiSettings:BaseUrl"];
    }
    /// <summary>
    /// Class ánh xạ phản hồi JSON trả về từ API /api/payment/create
    /// </summary>
    public class ApiResponse
    {
        public bool Status { get; set; }
        public string Message { get; set; }
    }
    /// <summary>
    /// Dữ liệu trả về từ API danh sách gói Premium.
    /// </summary>
    public class PremiumPlanResponse
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public decimal Discount { get; set; }
        public int ExpiredDate { get; set; } // Số ngày hết hạn
    }

    /// <summary>
    /// Dữ liệu trả về từ API thanh toán.
    /// </summary>
    public class PaymentCreateResponse
    {
        [JsonPropertyName("paymentUrl")]
        public string RedirectUrl { get; set; }

        public string Message { get; set; }
    }
}
