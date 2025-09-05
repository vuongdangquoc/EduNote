using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using PRN231.DTOs.Payment;
using PRN231.Models;
using PRN231.Services.Interfaces;
using System.Security.Claims;

namespace PRN231.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentController : ControllerBase
    {
        private readonly IVnPayService _vnPayService;
		private readonly IPaymentService _paymentService;

		private readonly AppDbContext _context;
		public PaymentController(IVnPayService vnPayService, IPaymentService paymentService, AppDbContext context)
        {
            _vnPayService = vnPayService;
			_paymentService = paymentService;
            _context = context;
		}

        /// <summary>
        /// API tạo URL thanh toán cho người dùng hiện tại.
        /// </summary>
        /// <param name="req">Thông tin thanh toán bao gồm loại đơn hàng và redirect URL.</param>
        /// <returns>200 OK nếu thành công, 400 nếu có lỗi.</returns>
        [HttpPost("create")]
        [Authorize(Roles = "User")]
        public async Task<IActionResult> Create([FromBody] PaymentRequest req)
        {
            try
            {
                // Lấy ID người dùng từ token
                var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userIdStr) || !Guid.TryParse(userIdStr, out Guid userId))
                {
                    return Unauthorized(new { error = "Không xác định được người dùng từ token." });
                }

                // Gọi service tạo đơn
                var result = await _vnPayService.GeneratePaymentUrl(userId, req);

                // Ép kiểu dynamic để truy cập thuộc tính
                var success = (bool)result.GetType().GetProperty("Success")?.GetValue(result)!;
                var message = (string?)result.GetType().GetProperty("Message")?.GetValue(result);

                if (success)
                {
                    return Ok(new
                    {
                        status = true,
                        message = message ?? "Tạo thanh toán thành công"
                    });
                }

                return BadRequest(new
                {
                    status = false,
                    message = message ?? "Không thể tạo đơn thanh toán"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    status = false,
                    message = "Lỗi hệ thống: " + ex.Message
                });
            }
        }



        [HttpPost("DepositWallet")]
        [Authorize(Roles = "User")]
        public async Task<IActionResult> DepositWalletRequest([FromBody] DepositRequest req)
        {
            try
            {
                var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userIdStr) || !Guid.TryParse(userIdStr, out Guid userId))
                {
                    return Unauthorized("Không xác định được người dùng từ token.");
                }
                var url = await _vnPayService.DepositWallet(userId, req.Amount, req.redirectUrl);
                return Ok(new { paymentUrl = url });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = "Không thể tạo URL thanh toán", detail = ex.Message });
            }
        }

        /// <summary>
        /// Trần Đinh Đức
        /// Xử lý kết quả trả về từ VNPAY sau khi thanh toán.
        /// </summary>
        /// <returns>Kết quả thanh toán</returns>
        [HttpGet("return")]
        public async Task<IActionResult> Return()
        {
            try
            {
                var result = await _vnPayService.ValidateReturnDepositWalletData(Request.Query);

                var finalUrl = QueryHelpers.AddQueryString(result.RedirectUrl!, new Dictionary<string, string>
                    {
                        { "status", result.Status ? "success" : "fail" },
                        { "message", result.Message }
                    });

                return Redirect(finalUrl);
            }
            catch (Exception ex)
            {
                var fallback = "https://default-fe.com/payment-result";
                var errorUrl = QueryHelpers.AddQueryString(fallback, new Dictionary<string, string>
                {
                    { "status", "error" },
                    { "message", "Lỗi xử lý kết quả thanh toán" },
                    { "detail", ex.Message }
                });

                return Redirect(errorUrl);
            }
        }

		/// <summary>
		/// Lấy danh sách tất cả giao dịch Payment.
		/// </summary>
		[HttpGet]
		public async Task<IActionResult> GetAllPayments(
		[FromQuery] int? status,
		[FromQuery] string? keyword,
		[FromQuery] int page = 1,
		[FromQuery] int pageSize = 10) // mặc định 10
		{
			var query = _context.Payments
				.Include(p => p.User)
				.Include(p => p.Premium)
				.Include(p => p.Document)
				.AsQueryable();

			// ✅ Lọc theo trạng thái nếu có
			if (status.HasValue)
			{
				query = query.Where(p => (int)p.StatusCode == status.Value);
			}

			// ✅ Tìm kiếm theo tên User
			if (!string.IsNullOrWhiteSpace(keyword))
			{
				keyword = keyword.ToLower();
				query = query.Where(p =>
					p.User != null && p.User.Username.ToLower().Contains(keyword)
				);
			}

			// ✅ Đếm tổng trước khi phân trang
			var totalItems = await query.CountAsync();

			// ✅ Tính skip/take
			var skip = (page - 1) * pageSize;

			// ✅ Lấy dữ liệu phân trang
			var payments = await query
				.OrderByDescending(p => p.CreatedAt) // sắp xếp mới nhất trước
				.Skip(skip)
				.Take(pageSize)
				.ToListAsync();

			var result = payments.Select(p => new
			{
				p.Id,
				p.UserId,
				UserName = p.User?.Username,
				p.PremiumId,
				PremiumName = p.Premium?.Name,
				p.DocumentId,
				DocumentName = p.Document?.Title,
				p.PaymentAmount,
				p.PaymentType,
				Status = (int)p.StatusCode,
				CreatedAt = p.CreatedAt.ToString("yyyy-MM-dd HH:mm:ss"),
				p.RedirectUrl
			});

			return Ok(new
			{
				TotalItems = totalItems,
				Page = page,
				PageSize = pageSize,
				TotalPages = (int)Math.Ceiling(totalItems / (double)pageSize),
				Data = result
			});
		}





		/// <summary>
		/// Lấy chi tiết 1 giao dịch Payment theo Id
		/// </summary>
		[HttpGet("{id}")]
		public async Task<IActionResult> GetPaymentById(Guid id)
		{
			var payment = await _context.Payments
				.Include(p => p.User)      // load thông tin User
				.Include(p => p.Premium)   // load thông tin Premium
				.Include(p => p.Document)  // load thông tin Document
				.FirstOrDefaultAsync(p => p.Id == id);

			if (payment == null)
			{
				return NotFound();
			}

			return Ok(new
			{
				payment.Id,
				payment.UserId,
				UserName = payment.User?.Username,
				payment.PremiumId,
				PremiumName = payment.Premium?.Name,
				payment.DocumentId,
				DocumentName = payment.Document?.Title,
				payment.PaymentAmount,
				payment.PaymentType,
				payment.StatusCode,
				CreatedAt = payment.CreatedAt.ToString("yyyy-MM-dd HH:mm:ss"),
				payment.RedirectUrl
			});
		}

	}
}
