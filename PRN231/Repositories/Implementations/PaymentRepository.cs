using PRN231.Models;
using PRN231.Repositories.Interfaces;

namespace PRN231.Repositories.Implementations
{
    public class PaymentRepository : GenericRepository<Payment>, IPaymentRepository
    {
        public PaymentRepository(AppDbContext context) : base(context)
        {
        }
    }
}
