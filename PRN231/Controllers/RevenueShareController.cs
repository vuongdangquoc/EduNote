using Microsoft.AspNetCore.Mvc;
using OfficeOpenXml;
using PRN231.DTOs.Admin;
using PRN231.DTOs.RevenueShare;
using PRN231.Models;
using PRN231.Models.Enums;
using PRN231.Services.Interfaces;

namespace PRN231.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RevenueShareController : ControllerBase
    {
        private readonly IRevenueShareService _revenueShareService;

        public RevenueShareController(IRevenueShareService revenueShareService)
        {
            _revenueShareService = revenueShareService;
        }

        [HttpGet("GetAllWithUserAndDocument")]
        public async Task<IActionResult> GetAllWithUserAndDocumentAsync([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            var result = await _revenueShareService.GetAllWithUserAndDocumentAsync(page, pageSize);
            return Ok(result);
        }

        [HttpPost("filter")]
        public async Task<IActionResult> Filter([FromBody] RevenueShareFilterDto filterDto)
        {
            var (data, total) = await _revenueShareService.FilterRevenueSharesAsync(filterDto);
            return Ok(new
            {
                Total = total,
                Data = data
            });
        }

        [HttpPost("statistics")]
        public async Task<IActionResult> GetStatistics([FromBody] RevenueShareFilterDto filterDto)
        {
            var stats = await _revenueShareService.GetStatisticsAsync(filterDto);
            return Ok(stats);
        }


        [HttpPost("export-excel")]
        public async Task<IActionResult> ExportToExcel([FromBody] RevenueShareFilterDto filterDto)
        {
            // Cấu hình license EPPlus
            ExcelPackage.License.SetNonCommercialPersonal("Your Name"); // Hoặc SetNonCommercialOrganization("FPT University");

            var (data, _) = await _revenueShareService.FilterRevenueSharesAsync(filterDto);

            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("RevenueShare");

            // Tiêu đề cột
            worksheet.Cells[1, 1].Value = "Tài liệu";
            worksheet.Cells[1, 2].Value = "Người bán";
            worksheet.Cells[1, 3].Value = "Số tiền (VND)";
            worksheet.Cells[1, 4].Value = "Ngày tạo";
            worksheet.Cells[1, 5].Value = "Trạng thái";

            // Định dạng tiêu đề
            using (var headerRange = worksheet.Cells[1, 1, 1, 5])
            {
                headerRange.Style.Font.Bold = true;
                headerRange.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                headerRange.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
            }

            // Thêm dữ liệu
            for (int i = 0; i < data.Count; i++)
            {
                var item = data[i];
                int row = i + 2;

                worksheet.Cells[row, 1].Value = item.DocumentTitle;
                worksheet.Cells[row, 2].Value = item.Username;
                worksheet.Cells[row, 3].Value = item.Amount;
                worksheet.Cells[row, 3].Style.Numberformat.Format = "#,##0";
                worksheet.Cells[row, 4].Value = item.CreatedAt?.ToString("dd/MM/yyyy") ?? "N/A";

                // Mapping StatusCode
                worksheet.Cells[row, 5].Value = ((PRN231.Models.Enums.StatusCode)item.StatusCode) switch
                {
                    PRN231.Models.Enums.StatusCode.Pending => "Chờ duyệt",
                    PRN231.Models.Enums.StatusCode.Approved => "Đã duyệt",
                    PRN231.Models.Enums.StatusCode.Rejected => "Bị từ chối",
                    PRN231.Models.Enums.StatusCode.Deleted => "Đã xóa",
                    _ => "Không xác định"
                };

            }

            worksheet.Cells.AutoFitColumns();

            using var stream = new MemoryStream();
            await package.SaveAsAsync(stream); // dùng SaveAsAsync thay vì SaveAsync(token)
            stream.Position = 0;

            string excelName = $"RevenueShare_{DateTime.Now:yyyyMMddHHmmss}.xlsx";
            return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", excelName);
        }

        [HttpPost("update-status")]
        public async Task<IActionResult> UpdateStatus([FromBody] UpdateStatusRequest request)
        {
            if (request.Id == Guid.Empty)
            {
                return BadRequest("ID không hợp lệ");
            }

            var revenueShare = await _revenueShareService.GetByIdAsync(request.Id);
            if (revenueShare == null)
            {
                return NotFound("Bản ghi không tồn tại");
            }

            revenueShare.StatusCode = request.StatusCode;
            revenueShare.PaidAt = request.PaidAt;
            await _revenueShareService.UpdateAsync(request.Id, revenueShare);

            return Ok();
        }

        // Thầy Đức Mieko thêm tự động chạy api này nhé !!!
        [HttpPost("process-pending")]
        public async Task<IActionResult> ProcessPendingRevenueShares()
        {
            await _revenueShareService.ProcessPendingRevenueSharesAsync();
            return Ok(new { Message = "Đã xử lý các bản ghi doanh thu chờ duyệt." });
        }

        public class UpdateStatusRequest
        {
            public Guid Id { get; set; } 
            public StatusCode StatusCode { get; set; }
            public DateTime? PaidAt { get; set; }
        }
    }
}
