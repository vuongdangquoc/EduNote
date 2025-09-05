using PRN231.Models;

namespace PRN231.Repositories.Interfaces
{
    public interface IPremiumRepository : IGenericRepository<Premium>
    {
		IQueryable<Premium> GetAllPremiums();

	}
}
