using PRN231.Models;

namespace PRN231.Repositories.Interfaces
{
    public interface ILimitRepository : IGenericRepository<Limit>
    {
        Task ResetAllLimitsAsync();

    }
}
