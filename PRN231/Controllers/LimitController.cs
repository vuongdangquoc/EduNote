using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PRN231.Services.Interfaces;
using System.Security.Claims;

namespace PRN231.Controllers
{
    /// <summary>
    /// Trần đình đức
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class LimitController : ControllerBase
    {
        private readonly ILimitService _limitService;
        public LimitController(ILimitService limitService)
        {
            _limitService = limitService;
        }

        [HttpPost("admin/reset-limits")]
        public async Task<IActionResult> ResetLimits()
        {
            await _limitService.ResetLimitsMonthlyAsync();
            return Ok(new { Message = "Đã reset giới hạn hàng tháng cho tất cả người dùng." });
        }

    }
}
