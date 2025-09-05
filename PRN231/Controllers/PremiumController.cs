using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PRN231.DTOs.Payment;
using PRN231.DTOs.Premium;
using PRN231.Models;
using PRN231.Services.Interfaces;

namespace PRN231.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PremiumController : ControllerBase
    {
        private readonly IPremiumService _premiumService;

        public PremiumController(IPremiumService premiumService)
        {
            _premiumService = premiumService;
        }

        /// <summary>
        /// Trần Đình Đức
        /// Lấy danh sách tất cả các gói Premium.
        /// </summary>
        /// <returns>Danh sách các gói Premium.</returns>
        [HttpGet]
        public async Task<IActionResult> GetAllPremiums()
        {
            var premiums = await _premiumService.GetAllAsync();
            return Ok(premiums.Select(p => new
            {
                p.Id,
                p.Name,
                p.Description,
                p.Price,
                p.Discount,
                p.ExpiredDate
            }));
        }

        /// <summary>
        /// Trần đình đức
        /// Lấy thông tin chi tiết của một gói Premium theo ID.
        /// </summary>
        /// <param name="id">ID của gói Premium.</param>
        /// <returns>Thông tin chi tiết của gói Premium.</returns>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetPremiumById(Guid id)
        {
            var premium = await _premiumService.GetByIdAsync(id);
            if (premium == null)
            {
                return NotFound();
            }

            return Ok(new
            {
                premium.Id,
                premium.Name,
                premium.Description,
                premium.Price,
                premium.Discount,
                premium.ExpiredDate
            });
        }

        /// <summary>
        /// trần đình đức
        /// Tạo mới một gói Premium.
        /// </summary>
        /// <param name="createPremiumDto">Dữ liệu tạo mới gói Premium.</param>
        /// <returns>Gói Premium vừa được tạo.</returns>
        [HttpPost]
        //[Authorize(Roles = "Moderator, Admin")]
        public async Task<IActionResult> CreatePremium([FromBody] CreatePremiumDto createPremiumDto)
        {
            if (createPremiumDto == null)
            {
                return BadRequest("Invalid premium data.");
            }

            var createdPremium = new Premium
            {
                Name = createPremiumDto.Name,
                Description = createPremiumDto.Description,
                Price = createPremiumDto.Price,
                Discount = createPremiumDto.Discount,
                ExpiredDate = createPremiumDto.ExpiredDate
            };

            await _premiumService.AddAsync(createdPremium);

            return CreatedAtAction(nameof(GetPremiumById), new { id = createdPremium.Id }, createdPremium);
        }

        /// <summary>
        /// trần đình đức
        /// Cập nhật thông tin một gói Premium theo ID.
        /// </summary>
        /// <param name="id">ID của gói Premium cần cập nhật.</param>
        /// <param name="updatePremiumDto">Dữ liệu cập nhật gói Premium.</param>
        /// <returns>Trạng thái cập nhật.</returns>
        [HttpPut("{id}")]
        //[Authorize(Roles = "Moderator, Admin")]
        public async Task<IActionResult> UpdatePremium(Guid id, [FromBody] CreatePremiumDto updatePremiumDto)
        {
            if (updatePremiumDto == null)
            {
                return BadRequest("Invalid premium data.");
            }

            var existingPremium = await _premiumService.GetByIdAsync(id);
            if (existingPremium == null)
            {
                return NotFound();
            }

            existingPremium.Name = updatePremiumDto.Name;
            existingPremium.Description = updatePremiumDto.Description;
            existingPremium.Price = updatePremiumDto.Price;
            existingPremium.Discount = updatePremiumDto.Discount;
            existingPremium.ExpiredDate = updatePremiumDto.ExpiredDate;

            await _premiumService.UpdateAsync(id, existingPremium);

            return NoContent();
        }

		[HttpGet("filter")]
		public async Task<IActionResult> GetFilterPremiums([FromQuery] PremiumFilterRequest? filter)
		{
			filter ??= new PremiumFilterRequest();
			var result = await _premiumService.GetFilterPremiumsAsync(filter);
			return Ok(result);
		}
	}
}
