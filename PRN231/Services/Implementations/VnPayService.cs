using PRN231.DTOs.Payment;
using PRN231.Models;
using PRN231.Models.Enums;
using PRN231.Services.Interfaces;
using System.Net;
using System.Security.Cryptography;
using System.Text;

namespace PRN231.Services.Implementations
{
    /// <summary>
    /// Trần Đình Đức
    /// Dịch vụ tích hợp thanh toán với cổng VNPAY.
    /// </summary>
    public class VnPayService : IVnPayService
    {
        private readonly IConfiguration _config;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IPaymentService _paymentService;
        private readonly IPremiumService _premiumService;
        private readonly IDocumentService _documentService;
        private readonly IAppUserService _appUserSerivce;
        private readonly IRevenueShareService _revenueShareService;
        private readonly ILimitService _limitService;
        private readonly IGenericService<DepositHistory> _depositHistoryService;

        public VnPayService(
            IConfiguration config,
            IHttpContextAccessor httpContextAccessor,
            IPaymentService paymentService,
            IPremiumService premiumService,
            IDocumentService documentService,
            IAppUserService appUserSerivce,
            IRevenueShareService revenueShareService,
            ILimitService limitService,
            IGenericService<DepositHistory> depositHistoryService)
        {
            _config = config;
            _httpContextAccessor = httpContextAccessor;
            _paymentService = paymentService;
            _premiumService = premiumService;
            _documentService = documentService;
            _appUserSerivce = appUserSerivce;
            _revenueShareService = revenueShareService;
            _limitService = limitService;
            _depositHistoryService = depositHistoryService;
        }

        /// <summary>
        /// Tạo đơn thanh toán và cập nhật số dư ví nếu cần.
        /// </summary>
        /// <param name="userId">ID người dùng thực hiện thanh toán.</param>
        /// <param name="req">Yêu cầu thanh toán bao gồm loại đơn, ID đơn và redirect URL.</param>
        /// <returns>Trả về true nếu tạo đơn thành công, ngược lại ném lỗi.</returns>
        /// <exception cref="ArgumentException">Khi người dùng hoặc đơn hàng không tồn tại.</exception>
        /// <exception cref="InvalidOperationException">Khi không thể thanh toán do lỗi hệ thống hoặc số dư không đủ.</exception>
        public async Task<object> GeneratePaymentUrl(Guid userId, PaymentRequest req)
        {
            try
            {
                var user = await _appUserSerivce.GetByIdAsync(userId)
                           ?? throw new ArgumentException("Người dùng không tồn tại", nameof(userId));

                var payment = new Payment
                {
                    UserId = userId,
                    PaymentType = req.OrderType,
                    StatusCode = StatusCode.Pending,
                    CreatedAt = DateTime.UtcNow,
                    RedirectUrl = "null",
                };

                decimal? amount = null;

                switch (req.OrderType)
                {
                    case PaymentType.Premium:
                        var premium = await _premiumService.GetByIdAsync(req.OrderId)
                                     ?? throw new ArgumentException("Gói premium không tồn tại", nameof(req.OrderId));
                        amount = premium.Price * (1 - premium.Discount / 100);
                        payment.PremiumId = req.OrderId;
                        payment.StatusCode = StatusCode.Approved;
                        var limit = await _limitService.GetByIdAsync(userId);
                        limit.MaxDocuments = 100;
                        limit.MaxFlashcardSets = 100;
                        limit.MaxFlashcards = 10000;
                        limit.MaxStorageMB = 100;
                        await _limitService.UpdateAsync(userId, limit);
                        break;

                    case PaymentType.Document:
                        var document = await _documentService.GetByIdAsync(req.OrderId)
                                       ?? throw new ArgumentException("Tài liệu không tồn tại", nameof(req.OrderId));
                        amount = document.Price;
                        payment.DocumentId = req.OrderId;
                        break;

                    default:
                        throw new ArgumentOutOfRangeException(nameof(req.OrderType), "Loại thanh toán không hợp lệ");
                }

                if (amount.HasValue)
                {
                    if (user.DepositWallet < amount.Value)
                        throw new InvalidOperationException("Số dư ví không đủ để thanh toán");

                    user.DepositWallet -= amount.Value;
                    payment.PaymentAmount = amount.Value;

                    await _appUserSerivce.UpdateAsync(user.Id, user);
                }

                await _paymentService.AddAsync(payment);

                return new { Success = true, Message = "Tạo đơn thanh toán thành công" };
            }
            catch (Exception ex)
            {
                return new { Success = false, Message = ex.Message };
            }
        }


        public async Task<string> DepositWallet(Guid userId, decimal amount, string url)
        {
            try
            {
                var depositHistory = new DepositHistory
                {
                    UserId = userId,
                    Amount = amount,
                    RedirectUrl = url,
                };

                await _depositHistoryService.AddAsync(depositHistory);

                var vnp_TmnCode = _config["VnPay:TmnCode"];
                var vnp_HashSecret = _config["VnPay:HashSecret"];
                var vnp_Url = _config["VnPay:BaseUrl"];
                var request = _httpContextAccessor.HttpContext.Request;
                var vnp_ReturnUrl = $"{request.Scheme}://{request.Host}/api/Payment/return";

                // Lấy IP client
                var vnp_IpAddr = request.HttpContext.Connection.RemoteIpAddress?.ToString() ?? "127.0.0.1";
                if (request.Headers.ContainsKey("X-Forwarded-For"))
                    vnp_IpAddr = request.Headers["X-Forwarded-For"].ToString().Split(',')[0].Trim();

                var vnp_Params = new SortedList<string, string>
                {
                    ["vnp_Version"] = "2.1.0",
                    ["vnp_Command"] = "pay",
                    ["vnp_TmnCode"] = vnp_TmnCode,
                    ["vnp_Amount"] = ((int)(amount * 100)).ToString(),
                    ["vnp_CreateDate"] = DateTime.UtcNow.ToString("yyyyMMddHHmmss"),
                    ["vnp_CurrCode"] = "VND",
                    ["vnp_IpAddr"] = vnp_IpAddr,
                    ["vnp_Locale"] = "vn",
                    ["vnp_OrderInfo"] = "Nap Tien Vao Vi",
                    ["vnp_OrderType"] = "other",
                    ["vnp_ReturnUrl"] = vnp_ReturnUrl,
                    ["vnp_TxnRef"] = depositHistory.Id.ToString("N")
                };

                var signData = BuildQueryString(vnp_Params);
                var vnp_SecureHash = HmacSHA512(vnp_HashSecret, signData);

                return $"{vnp_Url}?{signData}&vnp_SecureHash={vnp_SecureHash}";
            }
            catch (Exception ex)
            {
                // Có thể log ra logger
                throw new InvalidOperationException("Không thể tạo URL thanh toán", ex);
            }
        }

        public async Task<VnPayResult> ValidateReturnDepositWalletData(IQueryCollection query)
        {
            var message = "Đang xử lý";
            var result = new VnPayResult();
            try
            {
                var vnp_HashSecret = _config["VnPay:HashSecret"];
                var vnp_Params = new SortedList<string, string>();

                foreach (var (key, value) in query)
                {
                    if (!string.Equals(key, "vnp_SecureHash", StringComparison.OrdinalIgnoreCase))
                        vnp_Params.Add(key, value);
                }

                var receivedHash = query["vnp_SecureHash"];
                var signData = BuildQueryString(vnp_Params);
                var computedHash = HmacSHA512(vnp_HashSecret, signData);

                if (!string.Equals(receivedHash, computedHash, StringComparison.OrdinalIgnoreCase))
                {
                    return new VnPayResult { Status = false, Message = "Sai chữ ký" };
                }

                var depositHistoryId = Guid.Parse(query["vnp_TxnRef"].ToString());
                var depositHistory = await _depositHistoryService.GetByIdAsync(depositHistoryId);

                var user = await _appUserSerivce.GetByIdAsync(depositHistory.UserId);
                if (user == null) throw new ArgumentException("Người dùng không tồn tại", nameof(depositHistory.UserId));


                if (depositHistory == null)
                    return new VnPayResult { Status = false, Message = "Không tìm thấy đơn hàng" };

                var notification = new Notification
                {
                    UserId = user.Id,
                    Title = "Thông báo nạp tiền",
                    Message = $"Bạn đã nạp thành công {depositHistory.Amount} VNĐ vào ví.",
                    CreatedAt = DateTime.UtcNow,
                    IsRead = false
                };

                var responseCode = query["vnp_ResponseCode"];
                if (responseCode == "00")
                {
                    
                    depositHistory.Status = StatusCode.Approved;
                    user.DepositWallet += depositHistory.Amount;

                    await _appUserSerivce.UpdateAsync(user.Id, user);
                    message = "Thanh toán thành công";
                    result.Status = true;
                }
                else
                {
                    depositHistory.Status = StatusCode.Rejected;
                    message = "Thanh toán thất bại";
                    result.Status = false;
                }

                await _depositHistoryService.UpdateAsync(depositHistory.Id, depositHistory);

                result.RedirectUrl = depositHistory.RedirectUrl;
                result.Message = message;
                return result;
            }
            catch (Exception ex)
            {
                return new VnPayResult { Status = false, Message = $"Lỗi xử lý: {ex.Message}" };
            }
        }

        /// <summary>
        /// Trần Đình Đức
        /// Tạo chữ ký HMAC-SHA512 từ chuỗi dữ liệu.
        /// </summary>
        private static string HmacSHA512(string key, string inputData)
        {
            using var hmac = new HMACSHA512(Encoding.UTF8.GetBytes(key));
            var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(inputData));
            return BitConverter.ToString(hash).Replace("-", "").ToLower();
        }

        /// <summary>
        /// Tran Đình Đức
        /// Tạo chuỗi query string từ danh sách tham số đã sắp xếp.
        /// </summary>
        private static string BuildQueryString(SortedList<string, string> values)
        {
            return string.Join("&", values.Select(x =>
                $"{WebUtility.UrlEncode(x.Key)}={WebUtility.UrlEncode(x.Value)}"));
        }
        
        //ngoc nam get ALL
        public async Task<IEnumerable<Payment>> GetPayment()
        {
            return await _paymentService.GetAllAsync();
        }
    }
}
