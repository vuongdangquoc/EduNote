using Azure.Core;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PRN231.DTOs.AppUser;
using PRN231.DTOs.Document;
using PRN231.DTOs.Moderator;
using PRN231.Models;
using PRN231.Models.Enums;
using PRN231.Services.Implementations;
using PRN231.Services.Interfaces;
using System.Security.Cryptography;
using System.Text;

namespace PRN231.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	//[Authorize(Roles = "SuperAdmin")]
	public class ModeratorManageController : ControllerBase
	{
		private readonly IAppUserService _appUserService;

		public ModeratorManageController(IAppUserService appUserService)
		{
			_appUserService = appUserService;
		}

		[HttpGet("filter")]
		public async Task<IActionResult> GetFilterModerators([FromQuery] ModeratorFilterRequest? moderatorFilterRequest)
		{
			// Nếu null thì gán mặc định
			moderatorFilterRequest ??= new ModeratorFilterRequest();

			var moderators = await _appUserService.GetFilterModeratorsAsync(moderatorFilterRequest);
			return Ok(moderators);
		}

		[HttpGet]
		public async Task<IActionResult> GetAllModerators()
		{
			var users = await _appUserService.GetAllAsync();
			var moderators = users.Where(u => u.Role == UserRole.Moderator);
			return Ok(moderators.Select(u => new
			{
				u.Id,
				u.Username,
				u.Email,
				u.Role,
				u.IsActive,
				u.CreatedAt
			}));
		}

		[HttpGet("{id}")]
		public async Task<IActionResult> GetModeratorById(Guid id)
		{
			var user = await _appUserService.GetByIdAsync(id);
			if (user == null || user.Role != UserRole.Moderator)
				return NotFound("Không tìm thấy moderator.");
			return Ok(user);
		}

		[HttpPost]
		public async Task<IActionResult> CreateModerator([FromBody] CreateModeratorDto dto)
		{
			if (!ModelState.IsValid) return BadRequest(ModelState);

			var newUser = new AppUser
			{
				Username = dto.Username,
				Email = dto.Email,
				Password = BCrypt.Net.BCrypt.HashPassword(dto.Password),
				Role = UserRole.Moderator,
				IsActive = true,
				CreatedAt = DateTime.Now,
				IsEmailConfirmed = true,
				EmailConfirmationToken = "abc",
				ReportViolationCount = 0
			};

			await _appUserService.AddAsync(newUser);
			return CreatedAtAction(nameof(GetModeratorById), new { id = newUser.Id }, newUser);
		}

		[HttpPut("{id}")]
		public async Task<IActionResult> UpdateModerator(Guid id, [FromBody] UpdateModeratorDto dto)
		{
			if (!ModelState.IsValid) return BadRequest(ModelState);

			var user = await _appUserService.GetByIdAsync(id);
			if (user == null || user.Role != UserRole.Moderator)
				return NotFound("Không tìm thấy moderator.");

			user.IsActive = dto.IsActive;
			user.UpdatedAt = DateTime.Now;

			await _appUserService.UpdateAsync(id, user);
			return NoContent();
		}

		
	}
}
