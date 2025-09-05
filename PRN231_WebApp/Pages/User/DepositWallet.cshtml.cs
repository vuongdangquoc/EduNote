using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;

/// <summary>
/// Razor Page Model dùng để xử lý nạp tiền vào ví người dùng thông qua API.
/// </summary>
namespace PRN231_WebApp.Pages.User
{
    public class DepositWalletModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly string _apiBaseUrl;

        /// <summary>
        /// Constructor khởi tạo model với các dependency cần thiết.
        /// </summary>
        /// <param name="httpClientFactory">Factory để tạo HttpClient gọi API.</param>
        /// <param name="configuration">Truy cập cấu hình ứng dụng.</param>
        /// <param name="httpContextAccessor">Truy cập HttpContext hiện tại.</param>
        public DepositWalletModel(IHttpClientFactory httpClientFactory, IConfiguration configuration, IHttpContextAccessor httpContextAccessor)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
            _httpContextAccessor = httpContextAccessor;
            _apiBaseUrl = _configuration["ApiSettings:BaseUrl"];
        }

        /// <summary>
        /// Số tiền người dùng muốn nạp. Tối thiểu 5000 VNĐ.
        /// </summary>
        [BindProperty]
        [Range(5000, int.MaxValue, ErrorMessage = "Số tiền phải lớn hơn hoặc bằng 5.000đ.")]
        public int Amount { get; set; }

        /// <summary>
        /// Phương thức GET hiển thị form nạp tiền.
        /// </summary>
        public void OnGet(string status, string message)
        {
            if (!string.IsNullOrEmpty(status) && !string.IsNullOrEmpty(message))
            {
                var decodedMessage = Uri.UnescapeDataString(message);

                if (status.Equals("success", StringComparison.OrdinalIgnoreCase))
                {
                    TempData["Success"] = decodedMessage;
                }
                else if (status.Equals("fail", StringComparison.OrdinalIgnoreCase))
                {
                    TempData["Error"] = decodedMessage;
                }
            }
        }

        /// <summary>
        /// Xử lý khi người dùng submit form nạp tiền. Gọi API để tạo giao dịch và chuyển hướng đến cổng thanh toán nếu thành công.
        /// </summary>
        public async Task<IActionResult> OnPostAsync()
        {
            if (!User.Identity?.IsAuthenticated ?? true)
            {
                return RedirectToPage("/Login");
            }

            if (!ModelState.IsValid)
            {
                return Page();
            }

            var client = _httpClientFactory.CreateClient("ApiClient");

            var request = new DepositWalletRequest
            {
                Amount = Amount,
                RedirectUrl = $"{_httpContextAccessor.HttpContext.Request.Scheme}://{_httpContextAccessor.HttpContext.Request.Host}/user/depositwallet"
            };

            var response = await client.PostAsJsonAsync($"{_apiBaseUrl}/api/payment/depositwallet", request);

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<PaymentCreateResponse>();

                if (!string.IsNullOrEmpty(result?.RedirectUrl))
                {
                    return Redirect(result.RedirectUrl); // Redirect đến trang thanh toán (VNPAY)
                }

                TempData["Message"] = result?.Message ?? "Tạo đơn hàng thành công.";
                return RedirectToPage(); // Reload lại trang sau khi tạo đơn hàng thành công không cần redirect
            }

            TempData["ErrorMessage"] = "Đã xảy ra lỗi khi nạp tiền vào ví. Vui lòng thử lại.";
            return Page();
        }

        /// <summary>
        /// Model request nếu bạn cần gửi nhiều thuộc tính hơn trong tương lai.
        /// </summary>
        public class DepositWalletRequest
        {
            [Required]
            [Range(5000, int.MaxValue, ErrorMessage = "Số tiền phải lớn hơn hoặc bằng 5.000đ.")]
            public decimal Amount { get; set; }

            public string RedirectUrl { get; set; }
        }
    }
}
