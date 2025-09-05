using PRN231.Models;
using PRN231.Repositories.Interfaces;

namespace PRN231.Repositories.Implementations
{
    public class PremiumRepository : GenericRepository<Premium>, IPremiumRepository
    {
        public PremiumRepository(AppDbContext context) : base(context)
        {
        }
		public IQueryable<Premium> GetAllPremiums()
		{
			return _context.Premiums.AsQueryable();
		}

	}
}
