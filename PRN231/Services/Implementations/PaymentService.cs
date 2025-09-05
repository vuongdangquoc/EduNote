using PRN231.Models;
using PRN231.Repositories.Interfaces;
using PRN231.Services.Interfaces;

namespace PRN231.Services.Implementations
{
    public class PaymentService : GenericService<Payment>, IPaymentService
    {
        private readonly IPaymentRepository _paymentRepository;
        public PaymentService(IPaymentRepository repository) : base(repository)
        {
            _paymentRepository = repository;
        }
    }
}
