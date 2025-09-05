using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PRN231.DTOs.FlashcardSet;
using PRN231.Models;
using PRN231.Services.Implementations;
using PRN231.Services.Interfaces;
using System.Linq.Expressions;
using System.Security.Claims;

namespace PRN231.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FlashcardController : ControllerBase
    {
        private readonly IFlashcardService _flashcardService;
        private readonly IFlashcardSetService _flashcardSetService;
        private readonly ILimitService _limitService;
        private readonly IAppUserService _appUserService;

        public FlashcardController(
            IFlashcardService flashcardService,
            IFlashcardSetService flashcardSetService,
            ILimitService limitService,
            IAppUserService appUserService)
        {
            _flashcardService = flashcardService;
            _flashcardSetService = flashcardSetService;
            _limitService = limitService;
            _appUserService = appUserService;
        }

        /// <summary>
        /// Người làm Trần Đình Đức
        /// Lấy danh sách flashcard set theo người dùng, có phân trang, tìm kiếm và lọc trạng thái công khai.
        /// </summary>
        /// <param name="userId">ID người dùng (userId)</param>
        /// <param name="search">Chuỗi tìm kiếm áp dụng cho tiêu đề</param>
        /// <param name="isPublic">Trạng thái công khai (true = công khai, false = riêng tư, null = tất cả)</param>
        /// <param name="pageNumber">Số trang hiện tại (mặc định = 1)</param>
        /// <param name="pageSize">Số phần tử mỗi trang (mặc định = 10)</param>
        /// <returns>Danh sách FlashcardSet thỏa mãn các điều kiện và tổng số phần tử</returns>
        [HttpGet("private/paged")]
        [Authorize(Roles = "User")]
        public async Task<IActionResult> GetFlashcardByUser(
            string? search = null,
            bool? isPublic = true,
            int pageNumber = 1,
            int pageSize = 10)
        {
            try
            {
                // Lấy userId từ JWT (claim "sub")
                var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userIdStr) || !Guid.TryParse(userIdStr, out Guid userId))
                {
                    return Unauthorized("Không xác định được người dùng từ token.");
                }

                // Xây dựng danh sách các điều kiện lọc
                var filters = new List<Expression<Func<FlashcardSet, bool>>>
                {
                    fs => fs.Status == Models.Enums.StatusCode.Approved,
                    fs => fs.UserID == userId
                };

                if (isPublic.HasValue)
                {
                    filters.Add(fs => fs.IsPublic == isPublic.Value);
                }

                // Tìm kiếm theo tiêu đề
                Expression<Func<FlashcardSet, string>> searchExpr = x => x.Title;

                // Sắp xếp giảm dần theo ngày tạo
                Expression<Func<FlashcardSet, object>> orderBy = x => x.CreatedAt;

                // Gọi service lấy dữ liệu phân trang
                var (items, totalCount) = await _flashcardSetService.GetByPageWithUserAsync(
                    filters: filters,
                    orderBy: orderBy,
                    descending: true,
                    search: search,
                    searchExpression: searchExpr,
                    pageNumber: pageNumber,
                    pageSize: pageSize
                );

                // Trả về kết quả
                return Ok(new
                {
                    Total = totalCount,
                    Data = items.Select(i => new
                    {
                        i.ID,
                        i.Title,
                        i.Description,
                        i.Status,
                        i.CreatedAt,
                        i.Reports,
                        User = new
                        {
                            i.User.Id,
                            i.User.Username
                        }
                    })
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Lỗi hệ thống: {ex.Message}");
            }
        }

        [HttpGet("paged")]
        public async Task<IActionResult> GetFlashcardAll(
            string? search = null,
            bool? isPublic = true,
            int pageNumber = 1,
            int pageSize = 10)
        {
            try
            {

                // Xây dựng danh sách các điều kiện lọc
                var filters = new List<Expression<Func<FlashcardSet, bool>>>
                {
                    fs => fs.Status == Models.Enums.StatusCode.Approved,
                };

                if (isPublic.HasValue)
                {
                    filters.Add(fs => fs.IsPublic == isPublic.Value);
                }

                // Tìm kiếm theo tiêu đề
                Expression<Func<FlashcardSet, string>> searchExpr = x => x.Title;

                // Sắp xếp giảm dần theo ngày tạo
                Expression<Func<FlashcardSet, object>> orderBy = x => x.CreatedAt;

                // Gọi service lấy dữ liệu phân trang
                var (items, totalCount) = await _flashcardSetService.GetByPageWithUserAsync(
                    filters: filters,
                    orderBy: orderBy,
                    descending: true,
                    search: search,
                    searchExpression: searchExpr,
                    pageNumber: pageNumber,
                    pageSize: pageSize
                );

                // Trả về kết quả
                return Ok(new
                {
                    Total = totalCount,
                    Data = items.Select(i => new
                    {
                        i.ID,
                        i.Title,
                        i.Description,
                        i.Status,
                        i.CreatedAt,
                        i.Reports,
                        User = new
                        {
                            i.User.Username,
                            i.User.Id
                        }
                    })

                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Lỗi hệ thống: {ex.Message}");
            }
        }

        /// <summary>
        /// Người làm Trần Đình Đức
        /// Tạo mới một flashcard set và danh sách flashcard bên trong.
        /// </summary>
        /// <param name="createDto">Dữ liệu tạo set + danh sách flashcard</param>
        /// <returns>Thông tin set vừa tạo</returns>
        [HttpPost("create")]
        [Authorize(Roles = "User")]
        public async Task<IActionResult> CreateFlashcard([FromBody] FlashcardSetCreateDto createDto)
        {
            try
            {
                var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userIdStr) || !Guid.TryParse(userIdStr, out Guid userId))
                {
                    return Unauthorized("Không xác định được người dùng từ token.");
                }
                // Kiểm tra đầu vào có hợp lệ không
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                // Kiểm tra giới hạn
                var limit = await _limitService.GetByIdAsync(userId);
                if (limit == null)
                {
                    return BadRequest("Lỗi khi lấy thông tin giới hạn tài khoản.");
                }

                limit.FlashcardCount += createDto.Flashcards?.Count ?? 0;
                limit.FlashcardSetCount += 1;

                if (limit.FlashcardCount > limit.MaxFlashcards || limit.FlashcardSetCount > limit.MaxFlashcardSets)
                {
                    return BadRequest("Bạn đã vượt quá giới hạn số lượng flashcard hoặc flashcard set.");
                }

                // Tạo flashcard set
                var flashcardSet = new FlashcardSet
                {
                    Title = createDto.Title,
                    Description = createDto.Description,
                    UserID = userId,
                    IsPublic = createDto.IsPublic,
                };

                await _flashcardSetService.AddAsync(flashcardSet);

                // Kiểm tra tạo thất bại
                if (flashcardSet.ID == Guid.Empty)
                {
                    return BadRequest("Không thể tạo flashcard set.");
                }

                // Tạo flashcards nếu có
                if (createDto.Flashcards != null && createDto.Flashcards.Any())
                {
                    var flashcards = createDto.Flashcards.Select(f => new Flashcard
                    {
                        Term = f.Term,
                        Definition = f.Definition,
                        SetID = flashcardSet.ID
                    }).ToList();

                    foreach (var flashcard in flashcards)
                    {
                        await _flashcardService.AddAsync(flashcard);
                    }
                }

                // Cập nhật giới hạn
                await _limitService.UpdateAsync(userId, limit);

                // Trả về kết quả
                return Ok(new
                {
                    Status = true,
                    Data = new
                    {
                        flashcardSet.ID,
                        flashcardSet.Title,
                        flashcardSet.Description,
                        flashcardSet.IsPublic
                    }
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Lỗi hệ thống: {ex.Message}");
            }
        }

        /// <summary>
        /// Người làm Trần Đình Đức
        /// Cập nhật flashcard set và danh sách flashcard bên trong.
        /// </summary>
        /// <param name="updateDto">Dữ liệu cập nhật set + danh sách flashcard</param>
        /// <returns>Thông tin set vừa cập nhật</returns>
        [HttpPut("update")]
        [Authorize(Roles = "User")]
        public async Task<IActionResult> UpdateFlashcard([FromBody] FlashcardSetUpdateDto updateDto)
        {
            try
            {
                var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userIdStr) || !Guid.TryParse(userIdStr, out Guid userId))
                {
                    return Unauthorized("Không xác định được người dùng từ token.");
                }
                // Kiểm tra đầu vào có hợp lệ không
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                // Lấy flashcard set hiện tại
                var flashcardSet = await _flashcardSetService.GetByIdAsync(updateDto.Id);
                if (flashcardSet == null)
                {
                    return BadRequest("Flashcard set không tồn tại.");
                }

                // Kiểm tra quyền sở hữu
                if (flashcardSet.UserID != userId)
                {
                    return BadRequest("Bạn không có quyền cập nhật flashcard set này.");
                }

                // Kiểm tra trạng thái
                if (flashcardSet.Status == Models.Enums.StatusCode.Pending)
                {
                    return BadRequest("Flashcard set đang chờ duyệt, không thể cập nhật.");
                }

                // Kiểm tra giới hạn
                var limit = await _limitService.GetByIdAsync(userId);
                if (limit == null)
                {
                    return BadRequest("Lỗi khi lấy thông tin giới hạn tài khoản.");
                }

                // Tính số flashcard mới cần thêm
                var existingFlashcards = await _flashcardService.GetByPredicateAsync(f => f.SetID == flashcardSet.ID);
                var newFlashcards = updateDto.Flashcards?.Count(f => !existingFlashcards.Any(ef => ef.Term == f.Term && ef.Definition == f.Definition)) ?? 0;
                if (limit.FlashcardCount + newFlashcards > limit.MaxFlashcards)
                {
                    return BadRequest("Số lượng flashcard mới vượt quá giới hạn cho phép.");
                }

                // Cập nhật thông tin flashcard set
                flashcardSet.Title = updateDto.Title;
                flashcardSet.Description = updateDto.Description;
                flashcardSet.IsPublic = updateDto.IsPublic;

                await _flashcardSetService.UpdateAsync(updateDto.Id, flashcardSet);

                // Lấy danh sách flashcard hiện tại
                var existingFlashcardMap = existingFlashcards.ToDictionary(f => (f.Term, f.Definition), f => f.ID);

                // Xóa flashcard không còn trong danh sách mới
                foreach (var existing in existingFlashcards)
                {
                    if (!updateDto.Flashcards.Any(f => f.Term == existing.Term && f.Definition == existing.Definition))
                    {
                        await _flashcardService.DeleteAsync(existing.ID);
                        limit.FlashcardCount--;
                    }
                }

                // Thêm flashcard mới
                if (updateDto.Flashcards != null)
                {
                    foreach (var newFlashcard in updateDto.Flashcards)
                    {
                        if (!existingFlashcardMap.ContainsKey((newFlashcard.Term, newFlashcard.Definition)))
                        {
                            var flashcard = new Flashcard
                            {
                                Term = newFlashcard.Term,
                                Definition = newFlashcard.Definition,
                                SetID = flashcardSet.ID
                            };
                            await _flashcardService.AddAsync(flashcard);
                            limit.FlashcardCount++;
                        }
                    }
                }

                // Cập nhật giới hạn
                await _limitService.UpdateAsync(userId, limit);

                // Trả về kết quả
                return Ok(new
                {
                    Status = true,
                    Data = new
                    {
                        flashcardSet.ID,
                        flashcardSet.Title,
                        flashcardSet.Description,
                        flashcardSet.IsPublic
                    }
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Lỗi hệ thống: {ex.Message}");
            }
        }


        /// <summary>
        /// Người làm: Trần Đình Đức  
        /// Xóa mềm một flashcard set bằng cách cập nhật trạng thái thành Deleted.
        /// </summary>
        /// <param name="id">ID của flashcard set cần xóa</param>
        /// <returns>Trả về true nếu xóa thành công, hoặc lỗi nếu không tìm thấy hoặc có lỗi hệ thống</returns>
        [HttpDelete("delete")]
        [Authorize(Roles = "User, Moderator")]
        public async Task<IActionResult> DeleteFlashcard(Guid id)
        {
            try
            {
                var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userIdStr) || !Guid.TryParse(userIdStr, out Guid userId))
                {
                    return Unauthorized("Không xác định được người dùng từ token.");
                }
                var user = await _appUserService.GetByIdAsync(userId);
                // Lấy flashcard set theo ID
                var flashcardSet = await _flashcardSetService.GetByIdAsync(id);
                if (flashcardSet == null)
                {
                    return NotFound("Không tìm thấy set id");
                }
                if (user.Role.ToString() != "Moderator" && flashcardSet.UserID != userId)
                {
                    return BadRequest("Bạn không có quyền cập nhật flashcard set này.");
                }

                // Đánh dấu đã xóa (xóa mềm)
                flashcardSet.Status = Models.Enums.StatusCode.Deleted;

                // Cập nhật trạng thái trong cơ sở dữ liệu
                await _flashcardSetService.UpdateAsync(id, flashcardSet);

                // Cập nhật lại limit
                var limit = await _limitService.GetByIdAsync(userId);
                if (limit == null)
                {
                    return NotFound("Không tìm thấy limit id, có lỗi lúc tạo tài khoản");
                }
                int flashcardCount = await _flashcardService.CountAsync(f => f.SetID == id);
                limit.FlashcardCount -= flashcardCount;
                limit.FlashcardSetCount -= 1;
                await _limitService.UpdateAsync(userId, limit);

                // Trả về thành công
                return Ok(new
                {
                    Status = true,
                    Data = "Xóa thành công"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Đã xảy ra lỗi hệ thống: {ex.Message}");
            }
        }

        [HttpPut("Approve")]
        [Authorize(Roles = "Moderator")]
        public async Task<IActionResult> ApproveFlashcard(Guid id)
        {
            try
            {
                var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userIdStr) || !Guid.TryParse(userIdStr, out Guid userId))
                {
                    return Unauthorized("Không xác định được người dùng từ token.");
                }
                // Kiểm tra đầu vào có hợp lệ không
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                // Lấy flashcard set hiện tại
                var flashcardSet = await _flashcardSetService.GetByIdAsync(id);
                if (flashcardSet == null)
                {
                    return BadRequest("Flashcard set không tồn tại.");
                }

                // Cập nhật thông tin flashcard set
                flashcardSet.Status = Models.Enums.StatusCode.Approved;

                await _flashcardSetService.UpdateAsync(id, flashcardSet);

                // Trả về kết quả
                return Ok(new
                {
                    Status = true,
                    Data = new
                    {
                        flashcardSet.ID,
                        flashcardSet.Title,
                        flashcardSet.Description,
                        flashcardSet.IsPublic
                    }
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Lỗi hệ thống: {ex.Message}");
            }
        }

        /// <summary>
        /// Trần Đình Đức
        /// Lấy thông tin một Flashcard Set và danh sách Flashcards theo Set ID.
        /// </summary>
        /// <param name="id">ID của Flashcard Set</param>
        /// <returns>Thông tin Flashcard Set và danh sách Flashcards</returns>
        [HttpGet("get-by-setId")]
        public async Task<IActionResult> GetFlashcardBySetId(Guid id)
        {
            try
            {
                // Lấy flashcard set theo ID
                var flashcardSet = await _flashcardSetService.GetByIdAsync(id);
                if (flashcardSet == null)
                    return NotFound(new { message = "Không tìm thấy flashcard set với ID đã cho." });

                if (flashcardSet.Status == Models.Enums.StatusCode.Deleted)
                    return BadRequest(new { message = "Flashcard set đã bị xóa hoặc không tồn tại." });

                // Kiểm tra quyền truy cập nếu set không public
                if (!flashcardSet.IsPublic)
                {
                    var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                    if (string.IsNullOrEmpty(userIdStr) || !Guid.TryParse(userIdStr, out Guid userId))
                    {
                        return Unauthorized("Không xác định được người dùng từ token.");
                    }

                    if (flashcardSet.UserID != userId)
                        return Forbid("Bạn không có quyền truy cập vào flashcard set này.");
                }

                // Lấy danh sách flashcards thuộc set
                var flashcards = await _flashcardService.GetByPredicateAsync(f => f.SetID == id);

                // Trả về thông tin flashcard set và danh sách flashcards
                return Ok(new
                {
                    status = true,
                    data = new
                    {
                        flashcardSet.ID,
                        flashcardSet.Title,
                        flashcardSet.Description,
                        flashcardSet.IsPublic,
                        Flashcards = flashcards.Select(f => new
                        {
                            f.ID,
                            f.Term,
                            f.Definition
                        }).ToList()
                    }
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Đã xảy ra lỗi hệ thống.", detail = ex.Message });
            }
        }

        //ngoc nam lay tong flashcartset
        [HttpGet("sum")]
        public async Task<IActionResult> GetAllFlashCartSet()
        {
            try
            {
                // Gọi service để lấy toàn bộ flashcard
                var flashcardsSet = await _flashcardSetService.GetAllAsync();

                // Tính tổng số lượng flashcard
                var total = flashcardsSet.Count();

                // Trả về danh sách và tổng số
                return Ok(total);
                
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Lỗi khi lấy dữ liệu flashcard", detail = ex.Message });
            }
        }
        //ngoc nam lay tong flashcartset  da update
        [HttpGet("updateSum")]
        public async Task<IActionResult> GetUpdatedFlashcardSetCount()
        {
            try
            {
                var allSets = await _flashcardSetService.GetAllAsync();

                // Đếm các set có UpdatedAt khác null (tức là đã được sửa)
                int updatedCount = allSets.Count(set => set.UpdatedAt != null);

                return Ok(new
                {
                    UpdatedFlashcardSetCount = updatedCount
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = "Lỗi khi đếm số lượng FlashcardSet đã cập nhật",
                    detail = ex.Message
                });
            }
        }

        /// <summary>
        /// Người làm: Vũ Khánh Hoàng - Gỡ bộ thẻ khỏi hệ thống khi bị report.
        /// </summary>
        [HttpPut("DeactivateFromReport/{id:guid}")]
        public async Task<IActionResult> DeactivateFromReport(Guid id)
        {
            bool success = await _flashcardSetService.DeactivateAsync(id);
            if (success)
            {
                return Ok("Gỡ nội dung thành công!");
            }
            else
            {
                return BadRequest("Gỡ nội dung thất bại.");
            }
        }
        /// <summary>
        /// Người làm: Vũ Khánh Hoàng - Lấy 4 bộ thẻ mới nhất để hiện lên trang chủ
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>

        [HttpGet("GetTopPublic")]
        public async Task<IActionResult> GetTopPublicFlashcard(Guid id)
        {
            var list = await _flashcardSetService.GetTopPublicFlashcardAsync();
            if (list.Count == 0)
            {
                return BadRequest();
            }
            else
            {
                return Ok(list);
            }
        }
    }
}