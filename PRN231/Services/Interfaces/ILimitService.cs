using PRN231.Models;

namespace PRN231.Services.Interfaces
{
    public interface ILimitService : IGenericService<Limit>
    {
        Task ResetLimitsMonthlyAsync();

    }
}
