using PRN231.DTOs.Payment;
using PRN231.Models;

namespace PRN231.Services.Interfaces
{
    public interface IVnPayService
    {
        Task<object> GeneratePaymentUrl(Guid userId, PaymentRequest req);
        Task<string> DepositWallet (Guid userId, decimal amount, string redirectUrl);
        Task<VnPayResult> ValidateReturnDepositWalletData(IQueryCollection query);
    }

}
