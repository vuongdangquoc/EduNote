using PRN231.Models.Enums;

namespace PRN231.DTOs.Admin
{
    public class RevenueShareReportDto
    {
        public Guid Id { get; set; }
        public string Username { get; set; }
        public string DocumentTitle { get; set; }
        public decimal Amount { get; set; }
        public StatusCode? StatusCode { get; set; } // Thay IsPaid bằng StatusCode

        public DateTime? CreatedAt { get; set; }
        public DateTime? PaymentDate { get; set; }
    }

}
