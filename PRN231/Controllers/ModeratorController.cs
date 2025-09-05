using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PRN231.DTOs.Admin;
using PRN231.Services.Interfaces;
using System.Text;
using OfficeOpenXml;

namespace PRN231.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ModeratorController : ControllerBase
    {
        private readonly IAdminStatisticsService _adminStatisticsService;

        public ModeratorController(IAdminStatisticsService adminStatisticsService)
        {
            _adminStatisticsService = adminStatisticsService;
        }

        [HttpGet("moderator/statistics")]
        public async Task<IActionResult> GetStatistics(int? month = null, int? year = null)
        {
            var result = await _adminStatisticsService.GetStatisticsAsync(month, year, null, false);
            return Ok(result);
        }

        /// <summary>
        /// Xuất báo cáo thống kê cho Moderator dạng CSV/Excel
        /// </summary>
        [HttpGet("ExportStatistic")]
        public async Task<IActionResult> ExportStatistic(int? month, int? year, string format = "csv")
        {
            try
            {
                var statistics = await _adminStatisticsService.GetStatisticsAsync(month, year, null, false);

                if (statistics == null)
                {
                    return BadRequest("Không có dữ liệu để xuất báo cáo");
                }

                var fileName = $"BaoCaoThongKe_Moderator_{month ?? DateTime.Now.Month}_{year ?? DateTime.Now.Year}";

                if (format.ToLower() == "excel")
                {
                    var excelFile = GenerateExcelReport(statistics, month, year);
                    return File(excelFile, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"{fileName}.xlsx");
                }
                else
                {
                    var csvBytes = GenerateCsvReport(statistics, month, year);
                    return File(csvBytes, "text/csv; charset=utf-8", $"{fileName}.csv");
                }
            }
            catch (Exception ex)
            {
                return BadRequest($"Lỗi xuất báo cáo: {ex.Message}");
            }
        }

        private byte[] GenerateCsvReport(AdminStatisticDTO stats, int? month, int? year)
        {
            var csv = new StringBuilder();

            // BOM for Excel compatibility
            csv.Append('\ufeff');

            // Header với escape cho CSV
            csv.AppendLine(EscapeCsvField("BÁO CÁO THỐNG KÊ HỆ THỐNG - MODERATOR"));
            csv.AppendLine(EscapeCsvField($"Thời gian: Tháng {month ?? DateTime.Now.Month}/{year ?? DateTime.Now.Year}"));
            csv.AppendLine(EscapeCsvField($"Ngày xuất: {DateTime.Now:dd/MM/yyyy HH:mm}"));
            csv.AppendLine(); // Empty line

            // Thống kê tổng quan
            csv.AppendLine(EscapeCsvField("THỐNG KÊ TỔNG QUAN"));
            csv.AppendLine("\"Chỉ số\",\"Giá trị\"");
            csv.AppendLine($"\"Tổng số người dùng\",\"{stats.TotalUsers:N0}\"");
            csv.AppendLine($"\"Người dùng miễn phí\",\"{stats.TotalFreeUsers:N0}\"");
            csv.AppendLine($"\"Người dùng Premium\",\"{stats.TotalPremiumUsers:N0}\"");
            csv.AppendLine(); // Empty line

            // Doanh thu
            csv.AppendLine(EscapeCsvField("DOANH THU HỆ THỐNG"));
            csv.AppendLine("\"Loại doanh thu\",\"Số tiền (VND)\"");
            csv.AppendLine($"\"Doanh thu Premium\",\"{stats.TotalPremiumRevenue:N0}\"");
            csv.AppendLine($"\"Doanh thu tài liệu\",\"{stats.TotalDocumentRevenue:N0}\"");
            csv.AppendLine($"\"Tổng doanh thu\",\"{(stats.TotalPremiumRevenue + stats.TotalDocumentRevenue):N0}\"");
            csv.AppendLine(); // Empty line

            // Hoạt động kiểm duyệt
            csv.AppendLine(EscapeCsvField("HOẠT ĐỘNG KIỂM DUYỆT"));
            csv.AppendLine("\"Loại hoạt động\",\"Số lượng\"");
            csv.AppendLine($"\"Báo cáo nội dung\",\"{stats.TotalReports:N0}\"");
            csv.AppendLine($"\"Bộ thẻ bị gỡ\",\"{stats.TotalRemovedSets:N0}\"");
            csv.AppendLine($"\"Tài liệu bị gỡ\",\"{stats.TotalRemovedDocuments:N0}\"");
            csv.AppendLine($"\"Tài khoản bị khóa\",\"{stats.TotalLockedUsers:N0}\"");
            csv.AppendLine($"\"Tài khoản bị xóa\",\"{stats.TotalDeletedUsers:N0}\"");

            return Encoding.UTF8.GetBytes(csv.ToString());
        }

        private byte[] GenerateExcelReport(AdminStatisticDTO stats, int? month, int? year)
        {
            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("Báo cáo thống kê");

            // Header
            worksheet.Cells[1, 1].Value = "BÁO CÁO THỐNG KÊ HỆ THỐNG - MODERATOR";
            worksheet.Cells[1, 1].Style.Font.Bold = true;
            worksheet.Cells[1, 1].Style.Font.Size = 16;

            worksheet.Cells[2, 1].Value = $"Thời gian: Tháng {month ?? DateTime.Now.Month}/{year ?? DateTime.Now.Year}";
            worksheet.Cells[3, 1].Value = $"Ngày xuất: {DateTime.Now:dd/MM/yyyy HH:mm}";

            int row = 5;

            // Thống kê tổng quan
            worksheet.Cells[row, 1].Value = "THỐNG KÊ TỔNG QUAN";
            worksheet.Cells[row, 1].Style.Font.Bold = true;
            row++;

            worksheet.Cells[row, 1].Value = "Chỉ số";
            worksheet.Cells[row, 2].Value = "Giá trị";
            worksheet.Cells[row, 1].Style.Font.Bold = true;
            worksheet.Cells[row, 2].Style.Font.Bold = true;
            row++;

            var generalStats = new[]
            {
                ("Tổng số người dùng", stats.TotalUsers),
                ("Người dùng miễn phí", stats.TotalFreeUsers),
                ("Người dùng Premium", stats.TotalPremiumUsers)
            };

            foreach (var (name, value) in generalStats)
            {
                worksheet.Cells[row, 1].Value = name;
                worksheet.Cells[row, 2].Value = value;
                row++;
            }

            row += 2;

            // Doanh thu
            worksheet.Cells[row, 1].Value = "DOANH THU HỆ THỐNG";
            worksheet.Cells[row, 1].Style.Font.Bold = true;
            row++;

            worksheet.Cells[row, 1].Value = "Loại doanh thu";
            worksheet.Cells[row, 2].Value = "Số tiền (VND)";
            worksheet.Cells[row, 1].Style.Font.Bold = true;
            worksheet.Cells[row, 2].Style.Font.Bold = true;
            row++;

            var revenueStats = new[]
            {
                ("Doanh thu Premium", stats.TotalPremiumRevenue),
                ("Doanh thu tài liệu", stats.TotalDocumentRevenue),
                ("Tổng doanh thu", stats.TotalPremiumRevenue + stats.TotalDocumentRevenue)
            };

            foreach (var (name, value) in revenueStats)
            {
                worksheet.Cells[row, 1].Value = name;
                worksheet.Cells[row, 2].Value = value;
                worksheet.Cells[row, 2].Style.Numberformat.Format = "#,##0";
                if (name == "Tổng doanh thu")
                {
                    worksheet.Cells[row, 1].Style.Font.Bold = true;
                    worksheet.Cells[row, 2].Style.Font.Bold = true;
                }
                row++;
            }

            worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();
            return package.GetAsByteArray();
        }

        private string EscapeCsvField(string field)
        {
            if (string.IsNullOrEmpty(field))
                return "\"\"";

            // Escape quotes và wrap trong quotes nếu cần
            if (field.Contains("\"") || field.Contains(",") || field.Contains("\n") || field.Contains("\r"))
            {
                return "\"" + field.Replace("\"", "\"\"") + "\"";
            }

            return "\"" + field + "\"";
        }
    }
}
