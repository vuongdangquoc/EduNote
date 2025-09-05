using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OfficeOpenXml;
using PRN231.DTOs.AppUser;
using PRN231.DTOs.Login;
using PRN231.DTOs.Register;
using PRN231.DTOs.ResetPass;
using PRN231.Models.Enums;
using PRN231.Services.Interfaces;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.IO;
using OfficeOpenXml.Style;
using PRN231.Services.Implementations;
using static System.Net.WebRequestMethods;
using System.Drawing;

namespace PRN231.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AppUserController : ControllerBase
    {
        private readonly IAppUserService _appUserService;
        private readonly IConfiguration _config;
        private readonly IEmailService _email;
        private readonly IAuthService _auth;
        private readonly IWithdrawalHistoryService _withdrawalHistoryService;
        private readonly INotificationService _notificationService;

        public AppUserController(
            IAppUserService appUserService,
            IConfiguration config,
            IEmailService emailService,
            IAuthService auth,
            IWithdrawalHistoryService withdrawalHistoryService,
            INotificationService notificationService)
        {
            _appUserService = appUserService; // Sửa typo từ appUserSerivce
            _config = config;
            _email = emailService;
            _auth = auth;
            _withdrawalHistoryService = withdrawalHistoryService;
            _notificationService = notificationService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDTO request)
        {
            if (string.IsNullOrWhiteSpace(request.Username) ||
                string.IsNullOrWhiteSpace(request.Password))
                return BadRequest(new { Message = "Vui lòng nhập đầy đủ thông tin đăng nhập." });

            var user = await _appUserService.LoginAsync(request.Username, request.Password);
            if (user is null)
                return Unauthorized(new { Message = "Tài khoản hoặc mật khẩu không đúng." });

            var (access, refresh) = await _auth.GenerateTokensAsync(user);

            return Ok(new
            {
                Message = "Đăng nhập thành công",
                AccessToken = access,
                ExpiresIn = 900,
                RefreshToken = refresh,
                User = new { user.Id, user.Username, user.Email, user.Role, user.IsEmailConfirmed, user.BankAccount, user.BankNumber, user.PremiumExpiryDate, user.HasPassword }
            });
        }

        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh([FromBody] TokenRefreshDTO dto)
        {
            var pair = await _auth.RefreshAsync(dto.RefreshToken);
            return pair == null
                ? Unauthorized()
                : Ok(new
                {
                    AccessToken = pair.Value.access,
                    ExpiresIn = 900,
                    RefreshToken = pair.Value.refresh
                });
        }

        [HttpPost("logout")]
        public async Task<IActionResult> Logout([FromBody] TokenRefreshDTO dto)
        {
            await _auth.RevokeAsync(dto.RefreshToken);
            return Ok();
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequestDTO request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var user = await _appUserService.RegisterAsync(request);

            if (user == null)
                return Conflict(new { Message = "Tên người dùng hoặc email đã tồn tại." });

            return Ok(new
            {
                Message = "Đăng ký thành công",
                User = new
                {
                    user.Id,
                    user.Username,
                    user.Email,
                    user.Role,
                    user.IsEmailConfirmed
                }
            });
        }

        [HttpPost("google-login")]
        public async Task<IActionResult> GoogleLogin([FromBody] GoogleLoginDTO request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Email))
            {
                Console.WriteLine("Invalid GoogleLoginDTO: Email is null or empty.");
                return BadRequest(new { Message = "Thông tin email không hợp lệ." });
            }

            try
            {
                var user = await _appUserService.GetUserByEmailAsync(request.Email);
                if (user == null)
                {
                    user = await _appUserService.RegisterFromGoogleAsync(request.Name ?? "Unknown", request.Email);
                    if (user == null)
                    {
                        Console.WriteLine("Failed to register new user.");
                        return BadRequest(new { Message = "Không thể tạo tài khoản mới." });
                    }
                    Console.WriteLine($"New user registered: {user.Email}");
                }
                else
                {
                    Console.WriteLine($"User found: {user.Email}");
                }

                var (access, refresh) = await _auth.GenerateTokensAsync(user);

                return Ok(new
                {
                    Message = user.IsEmailConfirmed ? "Đăng nhập thành công" : "Đăng ký mới + Đăng nhập thành công",
                    AccessToken = access,
                    ExpiresIn = 900,
                    RefreshToken = refresh,
                    User = new
                    {
                        user.Id,
                        user.Username,
                        user.Email,
                        user.Role,
                        user.IsEmailConfirmed,
                        user.BankAccount,
                        user.BankNumber,
                        user.PremiumExpiryDate,
                        user.HasPassword
                    }
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GoogleLogin: {ex.Message}\n{ex.StackTrace}");
                return StatusCode(500, new { Message = "Lỗi hệ thống khi xử lý đăng nhập Google." });
            }
        }

        [HttpGet("confirm-email")]
        public async Task<IActionResult> ConfirmEmail(string token)
        {
            var user = await _appUserService.GetByTokenAsync(token);
            if (user == null)
            {
                return BadRequest("Token không hợp lệ.");
            }

            user.IsEmailConfirmed = true;
            user.EmailConfirmationToken = "";
            await _appUserService.UpdateAsync(user);

            return Redirect($"{_config["ClientUrl"]}/EmailConfirmed");
        }

        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequestDTO dto)
        {
            await _appUserService.GeneratePasswordResetAsync(dto.Email);
            return Ok(new { Message = "Nếu email hợp lệ, liên kết đặt lại mật khẩu đã được gửi." });
        }

        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequestDTO dto)
        {
            var ok = await _appUserService.ResetPasswordAsync(dto.Token, dto.NewPassword);
            if (!ok) return BadRequest("Token không hợp lệ hoặc đã hết hạn.");
            return Ok(new { Message = "Đặt lại mật khẩu thành công." });
        }

        [Authorize]
        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile([FromQuery] Guid id)
        {
            var userIdFromToken = User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value
                                  ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (userIdFromToken == null)
                return Unauthorized("Token không hợp lệ.");

            if (userIdFromToken != id.ToString())
                return Forbid("Bạn không được xem thông tin người dùng khác.");

            var dto = await _appUserService.GetProfileAsync(id);
            if (dto == null) return NotFound("Người dùng không tồn tại.");

            return Ok(dto);
        }

        [HttpPut("profile")]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateAccountRequestDTO dto)
        {
            var user = await _appUserService.GetByIdAsync(dto.Id);
            if (user == null) return NotFound("User not found");

            if (!string.IsNullOrWhiteSpace(dto.NewEmail) && dto.NewEmail != user.Email)
            {
                user.Email = dto.NewEmail;
                user.IsEmailConfirmed = false;
                user.EmailConfirmationToken = Guid.NewGuid().ToString();

                var confirmUrl = $"{_config["MainUrl"]}/api/AppUser/confirm-email?token={user.EmailConfirmationToken}";
                await _email.SendEmailAsync(
                    user.Email,
                    "Xác nhận Email",
                    $"<p>Chào {user.Username},</p><p>Vui lòng <a href='{confirmUrl}'>bấm vào đây</a> để xác nhận email của bạn.</p>"
                );
            }

            if (!string.IsNullOrWhiteSpace(dto.NewPassword))
            {
                if (dto.HasPassword)
                {
                    if (!BCrypt.Net.BCrypt.Verify(dto.CurrentPassword ?? "", user.Password))
                        return BadRequest("Mật khẩu hiện tại không đúng.");
                }

                user.Password = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
                user.HasPassword = true;
            }

            user.BankAccount = dto.BankAccount;
            user.BankNumber = dto.BankNumber;

            await _appUserService.UpdateAsync(user);
            return Ok(new { Message = "Cập nhật thành công" });
        }

        [HttpGet("Count")]
        public async Task<IActionResult> GetCountByAccount()
        {
            var dto = await _appUserService.GetAllAsync();
            var count = dto.Where(x => (int)x.Role == 1).Count();
            return Ok(count);
        }

        [HttpGet("GetAccount")]
        public async Task<IActionResult> GetAccountAndCreateAt()
        {
            var dto = await _appUserService.GetAllAsync();
            var filtered = dto.Where(x => (int)x.Role == 1);
            var result = filtered
                .GroupBy(x => new { x.CreatedAt.Month, x.CreatedAt.Year })
                .Select(g => new
                {
                    Month = g.Key.Month,
                    Year = g.Key.Year,
                    Count = g.Count()
                })
                .OrderBy(x => x.Year)
                .ThenBy(x => x.Month)
                .ToList();

            return Ok(result);
        }

        [HttpGet("CountToBan")]
        public async Task<IActionResult> GetBan()
        {
            var dto = await _appUserService.GetAllAsync();
            var count = dto.Where(x => x.IsActive == false).Count();
            return Ok(count);
        }

        [HttpPost("update-bank-account")]
        public async Task<IActionResult> UpdateBankAccount([FromBody] UpdateBankAccountRequest updateBankAccountRequest)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null || !Guid.TryParse(userIdClaim, out Guid userId))
            {
                return Unauthorized("User ID is not valid or not provided.");
            }

            if (string.IsNullOrWhiteSpace(updateBankAccountRequest.BankAccount))
            {
                return BadRequest("Bank account cannot be empty");
            }

            await _appUserService.UpdateUserBankAccount(userId, updateBankAccountRequest.BankAccount);
            return Ok("Bank account updated successfully");
        }

        [HttpGet("GetAllUsers")]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _appUserService.GetAllUsersAsync();
            if (users.Count == 0)
            {
                return BadRequest();
            }
            return Ok(users);
        }

        [HttpPost("UpdateStatus")]
        public async Task<IActionResult> UpdateStatus([FromBody] UpdateStatusDTO dto)
        {
            bool result = await _appUserService.UpdateStatusAsync(dto);
            return result ? Ok() : BadRequest();
        }

        [HttpPost("UpdateStatusRequest")]
        public async Task<IActionResult> UpdateStatusRequest([FromBody] UpdateStatusRequestDto dto)
        {
            var user = await _appUserService.GetByIdAsync(dto.Id);
            if (user == null) return NotFound("User not found");

            user.IsRequest = dto.IsRequest;
            await _appUserService.UpdateAsync(user);
            return Ok();
        }

        [HttpPut("IncreaseViolationCount/{reportId:guid}")]
        public async Task<IActionResult> IncreaseViolationCount(Guid reportId)
        {
            bool success = await _appUserService.IncreaseViolationCountAsync(reportId);
            return success ? Ok() : BadRequest();
        }

        [HttpGet("pending-withdrawals")]
        public async Task<IActionResult> GetPendingWithdrawals([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            var result = await _appUserService.GetUsersWithPendingRequestsAsync(page, pageSize);
            return Ok(result);
        }

        [HttpPost("approve-withdrawal")]
        public async Task<IActionResult> ApproveWithdrawal([FromBody] ApproveWithdrawalRequestDTO dto)
        {
            var success = await _appUserService.ApproveWithdrawalAsync(dto.UserId, _withdrawalHistoryService, _notificationService);
            if (!success)
            {
                return BadRequest(new { Message = "Không thể duyệt yêu cầu rút tiền." });
            }
            return Ok(new { Message = "Duyệt yêu cầu rút tiền thành công." });
        }

        [HttpPost("approve-withdrawals")]
        public async Task<IActionResult> ApproveWithdrawals([FromBody] ApproveWithdrawalsRequestDTO dto)
        {
            var success = await _appUserService.ApproveWithdrawalsAsync(dto.UserIds, _withdrawalHistoryService, _notificationService);
            if (!success)
            {
                return BadRequest(new { Message = "Một số yêu cầu rút tiền không thể duyệt." });
            }
            return Ok(new { Message = "Duyệt tất cả yêu cầu rút tiền thành công." });
        }

        [HttpPost("export-excel")]
        public async Task<IActionResult> ExportToExcel([FromBody] ExportWithdrawalsRequestDTO filterDto)
        {
            ExcelPackage.License.SetNonCommercialPersonal("Your Name");

            var result = await _appUserService.GetUsersWithPendingRequestsAsync(filterDto.Page, filterDto.PageSize);

            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("PendingWithdrawals");

            worksheet.Cells[1, 1].Value = "EduNote - Xử Lý Yêu Cầu Rút Tiền";
            worksheet.Cells[1, 1].Style.Font.Size = 16;
            worksheet.Cells[1, 1].Style.Font.Bold = true;
            worksheet.Cells[1, 1].Style.Font.Color.SetColor(Color.DarkBlue);
            worksheet.Cells[1, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            worksheet.Cells[1, 1, 1, 5].Merge = true;

            worksheet.Cells[2, 1].Value = $"Ngày xuất: {DateTime.Now:dd/MM/yyyy HH:mm:ss}";
            worksheet.Cells[2, 1].Style.Font.Italic = true;
            worksheet.Cells[2, 1].Style.Font.Size = 12;
            worksheet.Cells[2, 1, 2, 5].Merge = true;

            int headerRow = 4;
            worksheet.Cells[headerRow, 1].Value = "Tên người dùng";
            worksheet.Cells[headerRow, 2].Value = "Email";
            worksheet.Cells[headerRow, 3].Value = "Tên ngân hàng";
            worksheet.Cells[headerRow, 4].Value = "Số tài khoản";
            worksheet.Cells[headerRow, 5].Value = "Số tiền muốn rút";

            using (var headerRange = worksheet.Cells[headerRow, 1, headerRow, 5])
            {
                headerRange.Style.Font.Bold = true;
                headerRange.Style.Fill.PatternType = ExcelFillStyle.Solid;
                headerRange.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(200, 200, 200));
                headerRange.Style.Border.BorderAround(ExcelBorderStyle.Thin);
                headerRange.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            }

            int row = headerRow + 1;
            for (int i = 0; i < result.Items.Count; i++)
            {
                var item = result.Items[i];
                worksheet.Cells[row, 1].Value = item.Username;
                worksheet.Cells[row, 2].Value = item.Email;
                worksheet.Cells[row, 3].Value = item.BankAccount ?? "N/A";
                worksheet.Cells[row, 4].Value = item.BankNumber ?? "N/A";
                worksheet.Cells[row, 5].Value = item.WithdrawWallet;
                worksheet.Cells[row, 5].Style.Numberformat.Format = "#,##0 ₫";

                using (var dataRange = worksheet.Cells[row, 1, row, 5])
                {
                    dataRange.Style.Border.BorderAround(ExcelBorderStyle.Thin);
                }
                row++;
            }

            double totalWithdraw = (double)result.Items.Sum(item => item.WithdrawWallet);
            worksheet.Cells[row, 1].Value = "Tổng tiền thanh toán";
            worksheet.Cells[row, 1, row, 4].Merge = true;
            worksheet.Cells[row, 5].Value = totalWithdraw;
            worksheet.Cells[row, 5].Style.Numberformat.Format = "#,##0 ₫";
            using (var totalRange = worksheet.Cells[row, 1, row, 5])
            {
                totalRange.Style.Font.Bold = true;
                totalRange.Style.Fill.PatternType = ExcelFillStyle.Solid;
                totalRange.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(220, 220, 220));
                totalRange.Style.Border.BorderAround(ExcelBorderStyle.Medium);
            }

            worksheet.Cells.AutoFitColumns();

            using var stream = new MemoryStream();
            await package.SaveAsAsync(stream);
            stream.Position = 0;

            string excelName = $"PendingWithdrawals_{DateTime.Now:yyyyMMddHHmmss}.xlsx";
            return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", excelName);
        }

        public class ApproveWithdrawalRequestDTO
        {
            public Guid UserId { get; set; }
        }

        public class ApproveWithdrawalsRequestDTO
        {
            public List<Guid> UserIds { get; set; }
        }

        public class ExportWithdrawalsRequestDTO
        {
            public int Page { get; set; } = 1;
            public int PageSize { get; set; } = int.MaxValue;
        }
    }
}