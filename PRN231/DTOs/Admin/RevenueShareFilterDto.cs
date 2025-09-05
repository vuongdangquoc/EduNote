using PRN231.Models.Enums;

namespace PRN231.DTOs.Admin
{
    public class RevenueShareFilterDto
    {
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public StatusCode? StatusCode { get; set; } // Thay IsPaid bằng StatusCode
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}