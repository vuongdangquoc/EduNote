using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PRN231.Models;
using System.Security.Claims;

namespace PRN231.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class UserTransactionController : ControllerBase
	{

		private readonly AppDbContext _context;
		public UserTransactionController(AppDbContext context)
		{
			_context = context;
		}
		/// <summary>
		/// ✅ API lấy danh sách lịch sử nạp tiền của user
		/// </summary>
		[HttpGet("deposits")]
		public async Task<IActionResult> GetDepositHistory()
		{
			var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
			if (userIdClaim == null || !Guid.TryParse(userIdClaim, out Guid userId))
			{
				return Unauthorized("User ID is not valid or not provided.");
			}

			var deposits = await _context.DepositHistories
				.Where(d => d.UserId == userId)
				.OrderByDescending(d => d.CreatedAt)
				.Select(d => new
				{
					d.Id,
					d.Amount,
					d.Status,
					d.CreatedAt,
					d.RedirectUrl
				})
				.ToListAsync();

			return Ok(new
			{
				Total = deposits.Count,
				Deposits = deposits
			});
		}

		/// <summary>
		/// ✅ API lấy danh sách lịch sử rút tiền của user
		/// </summary>
		[HttpGet("withdrawals")]
		public async Task<IActionResult> GetWithdrawalHistory()
		{
			var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
			if (userIdClaim == null || !Guid.TryParse(userIdClaim, out Guid userId))
			{
				return Unauthorized("User ID is not valid or not provided.");
			}

			var withdrawals = await _context.WithdrawalHistories
				.Where(w => w.UserId == userId)
				.OrderByDescending(w => w.CreatedAt)
				.Select(w => new
				{
					w.Id,
					w.Amount,
					w.CreatedAt
				})
				.ToListAsync();

			return Ok(new
			{
				Total = withdrawals.Count,
				Withdrawals = withdrawals
			});
		}

		/// <summary>
		/// Helper lấy UserId từ JWT token
		/// </summary>
		private Guid GetUserIdFromToken()
		{
			var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
			return Guid.TryParse(userIdClaim, out var userId) ? userId : Guid.Empty;
		}

		[HttpGet("deposits/{userId}")]
		public async Task<IActionResult> GetDepositsByUserId(Guid userId)
		{
			var deposits = await _context.DepositHistories
				.Where(d => d.UserId == userId)
				.OrderByDescending(d => d.CreatedAt)
				.Select(d => new
				{
					d.Id,
					d.Amount,
					d.Status,
					d.CreatedAt,
					d.RedirectUrl
				})
				.ToListAsync();

			return Ok(new
			{
				UserId = userId,
				Total = deposits.Count,
				Deposits = deposits
			});
		}

		// ✅ API lấy danh sách lịch sử rút tiền theo userId (admin dùng)
		[HttpGet("withdrawals/{userId}")]
		public async Task<IActionResult> GetWithdrawalsByUserId(Guid userId)
		{
			var withdrawals = await _context.WithdrawalHistories
				.Where(w => w.UserId == userId)
				.OrderByDescending(w => w.CreatedAt)
				.Select(w => new
				{
					w.Id,
					w.Amount,
					w.CreatedAt
				})
				.ToListAsync();

			return Ok(new
			{
				UserId = userId,
				Total = withdrawals.Count,
				Withdrawals = withdrawals
			});
		}
	}
}
