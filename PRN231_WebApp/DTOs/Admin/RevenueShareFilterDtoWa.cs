using PRN231_WebApp.DTOs.Enums;

namespace PRN231_WebApp.DTOs.Admin
{
    public class RevenueShareFilterDtoWa
    {
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public StatusCode? StatusCode { get; set; } // Thay IsPaid bằng StatusCode
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
