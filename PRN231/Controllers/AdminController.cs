using Microsoft.AspNetCore.Mvc;
using PRN231.DTOs.Admin;
using PRN231.Services.Interfaces;
using System.Text;

namespace PRN231.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminController : ControllerBase
    {
        private readonly IPaymentService _paymentService;
        private readonly IAdminStatisticsService _adminStatisticsService;
        public AdminController(IAdminStatisticsService adminStatisticsService,IPaymentService paymentService)
        {
            _paymentService = paymentService;
            _adminStatisticsService = adminStatisticsService;
        }

        /// <summary>
        /// Tính tổng số tiền đã thanh toán từ tất cả giao dịch.
        /// </summary>
        [HttpGet("sum")]
        public async Task<IActionResult> GetPayment()
        {
            var dto = await _paymentService.GetAllAsync();

            var sum = dto.Where(x => (int)x.StatusCode == 1) // Lọc giao dịch thành công
                         .Sum(x => x.PaymentAmount);    // Tính tổng

            return Ok(new { total = sum });
        }

        /// <summary>
        /// Thống kê tổng hợp hệ thống cho admin (user, premium, doanh thu, report...).
        /// </summary>
        [HttpGet("statistics")]
        public async Task<IActionResult> GetStatistics(
            int? month = null,
            int? year = null,
            Guid? moderatorId = null)
        {
            // Phân biệt quyền SuperAdmin → sẽ nhận statistic đầy đủ hơn, truyền vào service
            bool isSuperAdmin = User.IsInRole("SuperAdmin"); // Nếu có dùng phân quyền

            var result = await _adminStatisticsService.GetStatisticsAsync(month, year, moderatorId, isSuperAdmin);
            return Ok(result);
        }

        [HttpGet("moderators")]
        public async Task<IActionResult> GetModerators()
        {
            var moderators = await _adminStatisticsService.GetActiveModeratorsAsync();
            return Ok(moderators);
        }

        [HttpGet("moderator-activities")]
        public async Task<IActionResult> GetModeratorActivities(int? month, int? year, Guid? moderatorId)
        {
            var activities = await _adminStatisticsService.GetModeratorActivitiesAsync(month, year, moderatorId);
            return Ok(activities);
        }

        /// <summary>
        /// Xuất báo cáo thống kê cho Super Admin dạng CSV/Excel
        /// </summary>
        [HttpGet("export-statistic")]
        public async Task<IActionResult> ExportStatistic(int? month, int? year, Guid? moderatorId, string format = "csv")
        {
            try
            {
                // Lấy dữ liệu thống kê đầy đủ (bao gồm moderator actions)
                var statistics = await _adminStatisticsService.GetStatisticsAsync(month, year, moderatorId, true);

                if (statistics == null)
                {
                    return BadRequest("Không có dữ liệu để xuất báo cáo");
                }

                var fileName = $"BaoCaoThongKe_SuperAdmin_{month ?? DateTime.Now.Month}_{year ?? DateTime.Now.Year}";

                if (moderatorId != null)
                {
                    fileName += $"_Moderator_{moderatorId.ToString().Substring(0, 8)}";
                }

                if (format.ToLower() == "excel")
                {
                    var excelFile = GenerateAdminExcelReport(statistics, month, year, moderatorId);
                    return File(excelFile, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                               $"{fileName}.xlsx");
                }
                else
                {
                    var csvBytes = GenerateAdminCsvReport(statistics, month, year, moderatorId);
                    return File(csvBytes, "text/csv; charset=utf-8", $"{fileName}.csv");
                }
            }
            catch (Exception ex)
            {
                return BadRequest($"Lỗi xuất báo cáo: {ex.Message}");
            }
        }

        private byte[] GenerateAdminCsvReport(AdminStatisticDTO stats, int? month, int? year, Guid? moderatorId)
        {
            var csv = new StringBuilder();

            // BOM for Excel compatibility
            csv.Append('\ufeff');

            // Header
            csv.AppendLine("BÁO CÁO THỐNG KÊ HỆ THỐNG - SUPER ADMIN");
            csv.AppendLine($"Thời gian: Tháng {month ?? DateTime.Now.Month}/{year ?? DateTime.Now.Year}");
            if (moderatorId != null)
            {
                csv.AppendLine($"Moderator được lọc: {moderatorId}");
            }
            csv.AppendLine($"Ngày xuất: {DateTime.Now:dd/MM/yyyy HH:mm}");
            csv.AppendLine();

            // Thống kê tổng quan
            csv.AppendLine("THỐNG KÊ TỔNG QUAN");
            csv.AppendLine("\"Chỉ số\",\"Giá trị\"");
            csv.AppendLine($"\"Tổng số người dùng\",\"{stats.TotalUsers:N0}\"");
            csv.AppendLine($"\"Người dùng miễn phí\",\"{stats.TotalFreeUsers:N0}\"");
            csv.AppendLine($"\"Người dùng Premium\",\"{stats.TotalPremiumUsers:N0}\"");
            csv.AppendLine();

            // Doanh thu
            csv.AppendLine("DOANH THU HỆ THỐNG");
            csv.AppendLine("\"Loại doanh thu\",\"Số tiền (VND)\"");
            csv.AppendLine($"\"Doanh thu Premium\",\"{stats.TotalPremiumRevenue:N0}\"");
            csv.AppendLine($"\"Doanh thu tài liệu\",\"{stats.TotalDocumentRevenue:N0}\"");
            csv.AppendLine($"\"Tổng doanh thu\",\"{(stats.TotalPremiumRevenue + stats.TotalDocumentRevenue):N0}\"");
            csv.AppendLine();

            // Hoạt động kiểm duyệt
            csv.AppendLine("HOẠT ĐỘNG KIỂM DUYỆT");
            csv.AppendLine("\"Loại hoạt động\",\"Số lượng\"");
            csv.AppendLine($"\"Báo cáo nội dung\",\"{stats.TotalReports:N0}\"");
            csv.AppendLine($"\"Bộ thẻ bị gỡ\",\"{stats.TotalRemovedSets:N0}\"");
            csv.AppendLine($"\"Tài liệu bị gỡ\",\"{stats.TotalRemovedDocuments:N0}\"");
            csv.AppendLine($"\"Tài khoản bị khóa\",\"{stats.TotalLockedUsers:N0}\"");
            csv.AppendLine($"\"Tài khoản bị xóa\",\"{stats.TotalDeletedUsers:N0}\"");
            csv.AppendLine();

            // Chi tiết hoạt động moderator (nếu có)
            if (stats.ModeratorActions != null && stats.ModeratorActions.Any())
            {
                csv.AppendLine("HOẠT ĐỘNG CÁC MODERATOR");
                csv.AppendLine("\"Moderator\",\"Xóa tài liệu\",\"Xóa bộ thẻ\",\"Khóa user\",\"Xóa user\",\"Tổng cộng\"");

                foreach (var mod in stats.ModeratorActions)
                {
                    var total = mod.RemoveDocument + mod.RemoveSet + mod.LockUser + mod.DeleteUser;
                    csv.AppendLine($"\"{mod.ModeratorName}\",\"{mod.RemoveDocument}\",\"{mod.RemoveSet}\",\"{mod.LockUser}\",\"{mod.DeleteUser}\",\"{total}\"");
                }
            }

            var encoding = new UTF8Encoding(true);
            return encoding.GetBytes(csv.ToString());
        }

        private byte[] GenerateAdminExcelReport(AdminStatisticDTO stats, int? month, int? year, Guid? moderatorId)
        {
            using var package = new OfficeOpenXml.ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("Báo cáo Super Admin");

            // Header
            worksheet.Cells[1, 1].Value = "BÁO CÁO THỐNG KÊ HỆ THỐNG - SUPER ADMIN";
            worksheet.Cells[1, 1].Style.Font.Bold = true;
            worksheet.Cells[1, 1].Style.Font.Size = 16;

            worksheet.Cells[2, 1].Value = $"Thời gian: Tháng {month ?? DateTime.Now.Month}/{year ?? DateTime.Now.Year}";
            if (moderatorId != null)
            {
                worksheet.Cells[3, 1].Value = $"Moderator được lọc: {moderatorId}";
                worksheet.Cells[4, 1].Value = $"Ngày xuất: {DateTime.Now:dd/MM/yyyy HH:mm}";
            }
            else
            {
                worksheet.Cells[3, 1].Value = $"Ngày xuất: {DateTime.Now:dd/MM/yyyy HH:mm}";
            }

            int row = 6;

            // Thống kê tổng quan
            worksheet.Cells[row, 1].Value = "THỐNG KÊ TỔNG QUAN";
            worksheet.Cells[row, 1].Style.Font.Bold = true;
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
            row++;

            // Doanh thu
            worksheet.Cells[row, 1].Value = "DOANH THU HỆ THỐNG";
            worksheet.Cells[row, 1].Style.Font.Bold = true;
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
                row++;
            }
            row++;

            // Hoạt động moderator (nếu có)
            if (stats.ModeratorActions != null && stats.ModeratorActions.Any())
            {
                worksheet.Cells[row, 1].Value = "HOẠT ĐỘNG CÁC MODERATOR";
                worksheet.Cells[row, 1].Style.Font.Bold = true;
                row++;

                // Headers
                var headers = new[] { "Moderator", "Xóa tài liệu", "Xóa bộ thẻ", "Khóa user", "Xóa user", "Tổng cộng" };
                for (int i = 0; i < headers.Length; i++)
                {
                    worksheet.Cells[row, i + 1].Value = headers[i];
                    worksheet.Cells[row, i + 1].Style.Font.Bold = true;
                }
                row++;

                // Data
                foreach (var mod in stats.ModeratorActions)
                {
                    var total = mod.RemoveDocument + mod.RemoveSet + mod.LockUser + mod.DeleteUser;
                    worksheet.Cells[row, 1].Value = mod.ModeratorName;
                    worksheet.Cells[row, 2].Value = mod.RemoveDocument;
                    worksheet.Cells[row, 3].Value = mod.RemoveSet;
                    worksheet.Cells[row, 4].Value = mod.LockUser;
                    worksheet.Cells[row, 5].Value = mod.DeleteUser;
                    worksheet.Cells[row, 6].Value = total;
                    row++;
                }
            }

            worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();
            return package.GetAsByteArray();
        }

    }
}
