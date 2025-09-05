using PRN231.Models.Enums;

namespace PRN231.DTOs.Admin
{
    public class RevenueShareViewModel
    {
        public Guid Id { get; set; }
        public string DocumentTitle { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public StatusCode StatusCode { get; set; }
        public DateTime? PaidAt { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
