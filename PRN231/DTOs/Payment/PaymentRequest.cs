using PRN231.Models.Enums;

namespace PRN231.DTOs.Payment
{
    public class PaymentRequest
    {
        public Guid OrderId { get; set; } // Mã đơn hàng, duy nhất
        public PaymentType OrderType { get; set; }
    }

}
