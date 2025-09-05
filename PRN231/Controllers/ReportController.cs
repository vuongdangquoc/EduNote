using Microsoft.AspNetCore.Mvc;
using PRN231.DTOs.Report;
using PRN231.Models;
using PRN231.Models.Enums;
using PRN231.Services.Interfaces;
using System.Security.Claims;

namespace PRN231.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportController : Controller
    {
        private readonly IReportService _reportService;
        private readonly IFlashcardSetService _flashcardSetService;
        private readonly IDocumentService _documentService;

        public ReportController(IReportService reportService, IFlashcardSetService flashcardSetService, IDocumentService documentService)
        {
            _reportService = reportService;
            _documentService = documentService;
            _flashcardSetService = flashcardSetService;
        }

        /// <summary>
        /// Người làm: Vũ Khánh Hoàng - Thêm báo cáo lỗi hệ thống.
        /// </summary>
        [HttpPost("AddSystemReport")]
        public IActionResult AddSystemReport([FromBody] ReportCreateDto reportDto)
        {
            bool isSuccess = _reportService.AddSystemReport(reportDto);
            if (isSuccess)
            {
                return Ok("Thêm báo cáo thành công!");
            }
            else
            {
                return BadRequest("Thêm báo cáo thất bại!");
            }
        }

        /// <summary>
        /// Người làm: Vũ Khánh Hoàng - Lấy báo cáo về nội dung (flashcard, document) từ người dùng
        /// </summary>
        [HttpGet("GetContentReports")]
        public async Task<IActionResult> GetContentReports()
        {
            List<ManageUserReportDTO> list = await _reportService.GetContentReportsAsync();
            if (list.Count == 0)
            {
                return BadRequest();
            }
            return Ok(list);
        }

        [HttpGet("summary")]
        public async Task<IActionResult> GetReportSummary()
        {
            var allReports = await _reportService.GetAllAsync();
            // Tổng số báo cáo
            int totalCount = allReports.Count();
            return Ok(totalCount);

        }
        [HttpGet("summaryReport")]
        public async Task<IActionResult> GetReporting()
        {
            try
            {
                var allReports = await _reportService.GetAllAsync();

                // Lấy số lượng báo cáo có StatusCode = 1 (đã xử lý)
                int handledReportCount = allReports.Where(a => (int)a.StatusCode == 1).Count();

                return Ok(handledReportCount
               );
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    Status = false,
                    Error = "Lỗi khi truy xuất dữ liệu báo cáo",
                    Detail = ex.Message
                });
            }
        }
        [HttpGet("summaryReportDocument")]
        public async Task<IActionResult> GetReporDocoment()
        {
            try
            {
                var allReports = await _reportService.GetAllAsync();

                // Lấy số lượng báo cáo có StatusCode = 1 (đã xử lý)
                int handledReportCount = allReports.Where(a => a.DocumentId != null).Count();

                return Ok(handledReportCount
               );
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    Status = false,
                    Error = "Lỗi khi truy xuất dữ liệu báo cáo",
                    Detail = ex.Message
                });
            }
        }

        [HttpGet("summaryReportFlascase")]
        public async Task<IActionResult> GetReporFlascasrt()
        {
            try
            {
                var allReports = await _reportService.GetAllAsync();

                // Lấy số lượng báo cáo có StatusCode = 1 (đã xử lý)
                int handledReportCount = allReports.Where(a => a.FlashcardSetId != null).Count();

                return Ok(handledReportCount
               );
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    Status = false,
                    Error = "Lỗi khi truy xuất dữ liệu báo cáo",
                    Detail = ex.Message
                });
            }
        }
        [HttpGet("summaryReportByDay")]
        public async Task<IActionResult> GetReportByDayOfWeek()
        {
            try
            {
                var allReports = await _reportService.GetAllAsync();

                var grouped = allReports
                    .Where(r => (int)r.StatusCode == 1)
                    .GroupBy(r => r.CreatedAt.DayOfWeek)
                    .Select(g => new
                    {
                        Day = g.Key.ToString(),     // ví dụ: Monday, Tuesday
                        Count = g.Count()
                    })
                    .OrderBy(g => g.Day);

                return Ok(grouped);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    Status = false,
                    Error = "Lỗi khi truy xuất dữ liệu báo cáo theo ngày",
                    Detail = ex.Message
                });
            }
        }

        /// <summary>
        /// Trần Đình Đức
        /// Gửi báo cáo nội dung hoặc lỗi hệ thống.
        /// Nếu cùng một nội dung bị báo cáo ≥ 3 lần, trạng thái sẽ chuyển sang "Pending".
        /// </summary>
        [HttpPost("ReportContent")]
        public async Task<IActionResult> ReportContent([FromBody] ReportRequestDto request)
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdStr) || !Guid.TryParse(userIdStr, out Guid userId))
            {
                return Unauthorized("Không xác định được người dùng từ token.");
            }

            try
            {
                // Kiểm tra trùng báo cáo nếu có TargetId
                if (request.TargetId.HasValue)
                {
                    bool hasReported = false;

                    if (request.IsDocument)
                    {
                        hasReported = await _reportService.ExistsAsync(r =>
                            r.UserId == userId && r.DocumentId == request.TargetId);
                    }
                    else
                    {
                        hasReported = await _reportService.ExistsAsync(r =>
                            r.UserId == userId && r.FlashcardSetId == request.TargetId);
                    }

                    if (hasReported)
                    {
                        return BadRequest(new
                        {
                            Status = false,
                            Message = "Bạn đã báo cáo nội dung này rồi."
                        });
                    }
                }

                // Tạo đối tượng báo cáo
                var report = new Report
                {
                    UserId = userId,
                    ReportType = request.ReportType,
                    StatusCode = Models.Enums.StatusCode.Pending,
                    CreatedAt = DateTime.UtcNow,
                    Description = request.Description?.Trim()
                };

                // Gắn thông tin nội dung nếu có
                if (request.TargetId.HasValue)
                {
                    if (request.IsDocument)
                    {
                        report.DocumentId = request.TargetId;

                        var existingReports = await _reportService.GetByPredicateAsync(r => r.DocumentId == request.TargetId);
                        int reportCount = existingReports.Count();

                        if (reportCount >= 3)
                        {
                            var document = await _documentService.GetByIdAsync(request.TargetId.Value);
                            if (document != null)
                            {
                                document.Status = Models.Enums.StatusCode.Pending;
                                await _documentService.UpdateAsync(document.ID, document);
                            }
                        }
                    }
                    else
                    {
                        report.FlashcardSetId = request.TargetId;

                        var existingReports = await _reportService.GetByPredicateAsync(r => r.FlashcardSetId == request.TargetId);
                        int reportCount = existingReports.Count();

                        if (reportCount >= 3)
                        {
                            var flashcardSet = await _flashcardSetService.GetByIdAsync(request.TargetId.Value);
                            if (flashcardSet != null)
                            {
                                flashcardSet.Status = Models.Enums.StatusCode.Pending;
                                await _flashcardSetService.UpdateAsync(flashcardSet.ID, flashcardSet);
                            }
                        }
                    }
                }

                await _reportService.AddAsync(report);

                return Ok(new
                {
                    Status = true,
                    Message = "Báo cáo đã được gửi thành công."
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    Status = false,
                    Error = "Lỗi khi gửi báo cáo.",
                    Detail = ex.Message
                });
            }
        }

        [HttpGet("system-errors")]
        public async Task<IActionResult> GetSystemErrorReports()
        {
            try
            {
                // Gọi hàm mới có Include Moderator
                var allReports = await _reportService.GetAllReportAsync();

                var systemErrorReports = allReports
                    .Where(r => r.ReportType == PRN231.Models.Enums.ReportType.SystemError)
                    .Select(r => new
                    {
                        r.Id,
                        r.Description,
                        r.StatusCode,
                        r.CreatedAt,
                        ModeratorName = r.Moderator?.Username,
                        r.ModeratorNote
                    });

                return Ok(systemErrorReports);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    Status = false,
                    Error = "Lỗi khi truy xuất các báo cáo SystemError",
                    Detail = ex.Message
                });
            }
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetReportById(Guid id)
        {
            // Gọi hàm mới có Include Moderator
            var report = await _reportService.GetByReportIdAsync(id);

            if (report == null)
                return NotFound();

            return Ok(new
            {
                report.Id,
                report.Description,
                report.StatusCode,
                ModeratorId = report.ModeratorID,         // ✅ thêm ID moderator đang gán
                ModeratorName = report.Moderator?.Username, // ✅ vẫn trả tên
                ModeratorNote = report.ModeratorNote,     // ✅ thêm note
                report.CreatedAt,
                report.UpdatedAt
            });
        }


        [HttpPut("{id}")]
        //[Authorize(Roles = "Moderator, Admin")]
        public async Task<IActionResult> UpdateReport(Guid id, [FromBody] UpdateReportDto updateReportDto)
        {
            if (updateReportDto == null)
            {
                return BadRequest("Invalid report data.");
            }

            var existingReport = await _reportService.GetByIdAsync(id);
            if (existingReport == null)
            {
                return NotFound();
            }

            existingReport.StatusCode = updateReportDto.StatusCode;
            existingReport.ModeratorID = updateReportDto.ModeratorID;
            existingReport.ModeratorNote = updateReportDto.ModeratorNote;
            existingReport.UpdatedAt = DateTime.Now;


            await _reportService.UpdateAsync(id, existingReport);

            return NoContent();
        }

        [HttpPost("assign-system-errors/{moderatorId:guid}")]
        public async Task<IActionResult> AssignSystemErrorReports(Guid moderatorId)
        {
            try
            {
                var allReports = await _reportService.GetAllAsync();

                var unassignedSystemErrors = allReports
                    .Where(r => r.ReportType == ReportType.SystemError && r.ModeratorID == null)
                    .ToList();

                if (!unassignedSystemErrors.Any())
                {
                    return Ok(new { Status = true, Message = "Không có report SystemError nào chưa được gán." });
                }

                foreach (var report in unassignedSystemErrors)
                {
                    report.ModeratorID = moderatorId;
                    report.UpdatedAt = DateTime.UtcNow;

                    // Cập nhật từng report bằng UpdateAsync
                    await _reportService.UpdateAsync(report.Id, report);
                }

                return Ok(new
                {
                    Status = true,
                    Message = $"Đã gán {unassignedSystemErrors.Count} report SystemError cho moderator {moderatorId}"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    Status = false,
                    Error = "Lỗi khi gán report SystemError cho moderator",
                    Detail = ex.Message
                });
            }
        }

        [HttpGet("filter")]
        public async Task<IActionResult> GetFilterSystemErrors([FromQuery] SystemErrorFilterRequest? filter)
        {
            filter ??= new SystemErrorFilterRequest();
            var result = await _reportService.GetFilterSystemErrorsAsync(filter);
            return Ok(result);
        }

    }
}
