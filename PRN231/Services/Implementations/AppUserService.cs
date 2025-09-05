using Microsoft.EntityFrameworkCore;
using PRN231.DTOs.Admin;
using PRN231.DTOs.AppUser;
using PRN231.DTOs.Moderator;
using PRN231.DTOs.Register;
using PRN231.Models;
using PRN231.Models.Enums;
using PRN231.Repositories.Interfaces;
using PRN231.Services.Interfaces;
using System.Globalization;

namespace PRN231.Services.Implementations
{
    public class AppUserService : GenericService<AppUser>, IAppUserService
	{
		private readonly IAppUserRepository _appUserRepository;
		private readonly IEmailService _emailService;
		private readonly IConfiguration _config;
		public AppUserService(IAppUserRepository repository, IEmailService emailService, IConfiguration configuration) : base(repository)
		{
			_appUserRepository = repository;
			_emailService = emailService;
			_config = configuration;
		}

		public async Task<bool> CheckIfUserRatedDocument(Guid userId, Guid documentId)
		{
			if (userId == Guid.Empty || documentId == Guid.Empty)
			{
				throw new ArgumentException("User ID and Document ID cannot be empty.");
			}
			var user = await _appUserRepository.GetUserByIdAsync(userId, x => x.Ratings);
			if (user == null)
			{
				throw new KeyNotFoundException($"User with ID {userId} not found.");
			}
			var result = user.Ratings
				.Any(r => r.DocumentID == documentId && r.UserID == userId);
			return result;
		}

		public async Task<bool> CheckUserBuyDocument(Guid userId, Guid documentId)
		{
			if (userId == Guid.Empty || documentId == Guid.Empty)
			{
				throw new ArgumentException("User ID and Document ID cannot be empty.");
			}
			var user = await _appUserRepository.GetUserByIdAsync(userId, x => x.PaymentReports, x => x.Documents);
			if (user == null)
			{
				throw new KeyNotFoundException($"User with ID {userId} not found.");
			}
			if (user.Documents.Any(x => x.ID == documentId))
			{
				return true; // User already owns the document
			}
			var result = user.PaymentReports
				.Any(pr => pr.DocumentId == documentId && pr.UserId == userId && pr.StatusCode == StatusCode.Approved);
			return result;
		}

		public async Task<UserInfoDTO> GetUserInfoAsync(Guid id)
		{
			var user = await _appUserRepository.GetByIdAsync(id);
			if (user == null)
			{
				throw new KeyNotFoundException($"User with ID {id} not found.");
			}
			return user.ToResponseDTO();
		}

		public async Task UpdateUserBankAccount(Guid userId, string bankAccount)
		{
			var user = await _appUserRepository.GetByIdAsync(userId);
			if (user == null)
			{
				throw new KeyNotFoundException($"User with ID {userId} not found.");
			}
			user.BankAccount = bankAccount;
			await _appUserRepository.UpdateAsync(user);
		}

		public async Task<AppUser?> LoginAsync(string username, string password)
		{
			var user = await _appUserRepository.GetByUsernameAsync(username);

			if (user == null) return null;

			if (!BCrypt.Net.BCrypt.Verify(password, user.Password)) return null;

			if (!user.IsActive) return null;

			return user;
		}



		// ... (các phần khác giữ nguyên)

		public async Task<AppUser> RegisterAsync(RegisterRequestDTO request)
		{
			var existingUser = await _appUserRepository.GetByUsernameOrEmailAsync(request.Username, request.Email);
			if (existingUser != null)
			{
				return null;
			}

			var emailConfirmationToken = Guid.NewGuid().ToString();

			var user = new AppUser
			{
				Username = request.Username,
				Email = request.Email,
				Password = BCrypt.Net.BCrypt.HashPassword(request.Password),
				CreatedAt = DateTime.UtcNow,
				Role = UserRole.User,
				IsActive = true,
				IsEmailConfirmed = false,
				EmailConfirmationToken = emailConfirmationToken,
				HasPassword = true,
				Limit = new Limit
				{
					MaxFlashcardSets = 5,
					MaxFlashcards = 100,
					MaxDocuments = 5,
					MaxStorageMB = 20,
					FlashcardSetCount = 0,
					FlashcardCount = 0,
					DocumentCount = 0,
					StorageUsed = 0,
					LastResetDate = DateTime.UtcNow
				}
			};

			await _appUserRepository.AddAsync(user);

			var confirmUrl = $"{_config["MainUrl"]}/api/AppUser/confirm-email?token={emailConfirmationToken}";
			await _emailService.SendEmailAsync(user.Email, "Xác nhận Email",
				$"<p>Chào {user.Username},</p><p>Vui lòng <a href='{confirmUrl}'>bấm vào đây</a> để xác nhận email của bạn.</p>");

			return user;
		}



		public async Task<AppUser?> GetUserByEmailAsync(string email)
		{
			return await _appUserRepository.GetByEmailAsync(email);
		}

		public async Task<AppUser> RegisterFromGoogleAsync(string name, string email)
		{
			try
			{
				var username = email.Split('@')[0];

				var user = new AppUser
				{
					Username = username,
					Email = email,
					Password = BCrypt.Net.BCrypt.HashPassword(Guid.NewGuid().ToString()),
					Role = UserRole.User,
					CreatedAt = DateTime.UtcNow,
					IsActive = true,
					IsEmailConfirmed = true,
					EmailConfirmationToken = Guid.NewGuid().ToString(),
					HasPassword = false,
					Limit = new Limit
					{
						MaxFlashcardSets = 5,
						MaxFlashcards = 100,
						MaxDocuments = 5,
						MaxStorageMB = 20,
						FlashcardSetCount = 0,
						FlashcardCount = 0,
						DocumentCount = 0,
						StorageUsed = 0,
						LastResetDate = DateTime.UtcNow
					}
				};

				await _appUserRepository.AddAsync(user);
				Console.WriteLine($"User {user.Email} added successfully.");
				return user;
			}
			catch (Exception ex)
			{
				Console.WriteLine($"Error in RegisterFromGoogleAsync: {ex.Message}\n{ex.StackTrace}");
				throw; // Ném lỗi để API trả về chi tiết lỗi
			}
		}

		public async Task<AppUser?> GetByTokenAsync(string token)
		{
			return await _appUserRepository.GetByTokenAsync(token);
		}
		public async Task UpdateAsync(AppUser user)
		{
			await _appUserRepository.UpdateAsync(user);
		}

		// Quên mật khẩu
		public async Task<bool> GeneratePasswordResetAsync(string email)
		{
			var user = await _appUserRepository.GetUserByEmailAsync(email);
			if (user == null) return false;

			user.PasswordResetToken = Guid.NewGuid().ToString();
			user.ResetTokenExpiry = DateTime.UtcNow.AddMinutes(30);
			await _appUserRepository.UpdateAsync(user);

			var link = $"{_config["ClientUrl"]}/ResetPassword?token={user.PasswordResetToken}";

            await _emailService.SendEmailAsync(user.Email, "Khôi phục mật khẩu",
				$"Click <a href='{link}'>ở đây</a> trong 30 phút để đặt lại mật khẩu.");
			return true;
		}

		public async Task<AppUser?> GetByResetTokenAsync(string token) =>
			await _appUserRepository.GetByResetTokenAsync(token);

		public async Task<bool> ResetPasswordAsync(string token, string newPwd)
		{
			var user = await _appUserRepository.GetByResetTokenAsync(token);
			if (user == null || user.ResetTokenExpiry < DateTime.UtcNow) return false;

			user.Password = BCrypt.Net.BCrypt.HashPassword(newPwd);
			user.PasswordResetToken = null;
			user.ResetTokenExpiry = null;
			await _appUserRepository.UpdateAsync(user);
			return true;
		}
		//
		public async Task<UserProfileDTO?> GetProfileAsync(Guid id)
		{
			var user = await _appUserRepository.GetByIdAsync(id);
			if (user == null) return null;

			return new UserProfileDTO
			{
				Id = user.Id,
				Username = user.Username,
				Email = user.Email,
				BankAccount = user.BankAccount,
				BankNumber = user.BankNumber,
				IsActive = user.IsActive,
				IsEmailConfirmed = user.IsEmailConfirmed,
				DepositWallet = user.DepositWallet,
                WithdrawWallet = user.WithdrawWallet,
				IsRequest = user.IsRequest
             };
		}

		public async Task<List<ManageUsersDTO>> GetAllUsersAsync()
		{
			List<AppUser> appUsers = await _appUserRepository.GetAllAsync();

			return appUsers.Select(u =>
			{
				string role = u.Role.ToString();

				return new ManageUsersDTO
				{
					Id = u.Id,
					Username = u.Username,
					Email = u.Email,
					IsActive = u.IsActive,
					ReportBanUntil = u.ReportBanUntil,
					ReportViolationCount = u.ReportViolationCount,
					Role = role
				};
			}).ToList();
		}

		public async Task<bool> UpdateStatusAsync(UpdateStatusDTO dto)
		{
			var user = await _appUserRepository.GetUserByIdAsync(dto.Id);
			if (user == null) return false;

			user.IsActive = dto.Status;
			bool result = await _appUserRepository.UpdateStatusAsync(user);
			return result;
		}

		public async Task<ModeratorListResponse> GetFilterModeratorsAsync(ModeratorFilterRequest filter)
		{
			var response = new ModeratorListResponse();

			var query = _appUserRepository.GetAllModerators();

			// ✅ Search an toàn
			if (!string.IsNullOrWhiteSpace(filter.Search))
			{
				string search = filter.Search.ToLower();
				query = query.Where(m =>
					(m.Username != null && m.Username.ToLower().Contains(search)) ||
					(m.Email != null && m.Email.ToLower().Contains(search))
				);
			}

			// ✅ Lọc trạng thái
			if (filter.IsActive.HasValue)
			{
				query = query.Where(m => m.IsActive == filter.IsActive.Value);
			}

			// ✅ Đếm tổng
			var totalCount = await query.CountAsync();

			// ✅ Phân trang an toàn
			int page = filter.Page <= 0 ? 1 : filter.Page;
			int pageSize = filter.PageSize <= 0 ? 10 : filter.PageSize;

			var mods = await query
				.OrderByDescending(m => m.CreatedAt)
				.Skip((page - 1) * pageSize)
				.Take(pageSize)
				.ToListAsync();

			response.TotalCount = totalCount;
			response.Items = mods.Select(m => new ModeratorResponseDTO
			{
				Id = m.Id,
				Username = m.Username,
				Email = m.Email,
				IsActive = m.IsActive,
				CreatedAt = m.CreatedAt
			}).ToList();

			return response;
		}

        public async Task<bool> IncreaseViolationCountAsync(Guid reportId)
        {
            var user = await _appUserRepository.GetByReportAsync(reportId);
            if (user != null)
            {
				user.ReportViolationCount++;
                if (user.ReportViolationCount >= 3)
                {
					user.IsActive = false;
					user.ReportBanUntil = DateTime.Now.AddMonths(1);
                }
                await _appUserRepository.UpdateAsync(user);
				return true;
            }
			return false;
        }
        //
        public async Task<PaginatedResult<AppUserWithdrawalDTO>> GetUsersWithPendingRequestsAsync(int page, int pageSize)
        {
            if (page <= 0) page = 1;
            if (pageSize <= 0) pageSize = 10;

            var allUsers = await _appUserRepository.GetAllAsync();

            var query = allUsers
                .Where(u => u.IsRequest && u.WithdrawWallet > 0
                         && !string.IsNullOrEmpty(u.BankAccount)
                         && !string.IsNullOrEmpty(u.BankNumber));

            var totalCount = query.Count();

            var users = query
                .OrderBy(u => u.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(u => new AppUserWithdrawalDTO
                {
                    Id = u.Id,
                    Username = u.Username,
                    Email = u.Email,
                    BankAccount = u.BankAccount,
                    BankNumber = u.BankNumber,
                    WithdrawWallet = u.WithdrawWallet
                }).ToList();

            return new PaginatedResult<AppUserWithdrawalDTO>
            {
                Items = users,
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            };
        }

        public async Task<bool> ApproveWithdrawalAsync(Guid userId, IWithdrawalHistoryService withdrawalHistoryService, INotificationService notificationService)
        {
            var user = await _appUserRepository.GetByIdAsync(userId);
            if (user == null || !user.IsRequest || user.WithdrawWallet <= 0)
            {
                return false;
            }

            // Lưu lịch sử rút tiền
            var withdrawal = new WithdrawalHistory
            {
                UserId = userId,
                Amount = user.WithdrawWallet,
                CreatedAt = DateTime.UtcNow
            };
            await withdrawalHistoryService.AddAsync(withdrawal);

            // Gửi thông báo
            var culture = new CultureInfo("vi-VN");

            var notification = new Notification
            {
                UserId = userId,
                Title = "Yêu cầu rút tiền được duyệt",
                Message = $"Yêu cầu rút {user.WithdrawWallet.ToString("C", culture)} vào tài khoản {user.BankAccount} ({user.BankNumber}) đã được duyệt.",
                CreatedAt = DateTime.UtcNow,
                IsRead = false
            };
            await notificationService.AddAsync(notification);

            // Cập nhật trạng thái người dùng
            user.IsRequest = false;
            user.WithdrawWallet = 0;
            await _appUserRepository.UpdateAsync(user);

            return true;
        }

        public async Task<bool> ApproveWithdrawalsAsync(List<Guid> userIds, IWithdrawalHistoryService withdrawalHistoryService, INotificationService notificationService)
        {
            bool allSuccess = true;

            foreach (var userId in userIds)
            {
                var user = await _appUserRepository.GetByIdAsync(userId);
                if (user == null || !user.IsRequest || user.WithdrawWallet <= 0)
                {
                    allSuccess = false;
                    continue;
                }

                // Lưu lịch sử rút tiền
                var withdrawal = new WithdrawalHistory
                {
                    UserId = userId,
                    Amount = user.WithdrawWallet,
                    CreatedAt = DateTime.UtcNow
                };
                await withdrawalHistoryService.AddAsync(withdrawal);

                // Gửi thông báo
                var culture = new CultureInfo("vi-VN");

                var notification = new Notification
                {
                    UserId = userId,
                    Title = "Yêu cầu rút tiền được duyệt",
                    Message = $"Yêu cầu rút {user.WithdrawWallet.ToString("C", culture)} vào tài khoản {user.BankAccount} ({user.BankNumber}) đã được duyệt.",
                    CreatedAt = DateTime.UtcNow,
                    IsRead = false
                };
                await notificationService.AddAsync(notification);

                // Cập nhật trạng thái người dùng
                user.IsRequest = false;
                user.WithdrawWallet = 0;
                await _appUserRepository.UpdateAsync(user);
            }
            return allSuccess;
        }
    }
}