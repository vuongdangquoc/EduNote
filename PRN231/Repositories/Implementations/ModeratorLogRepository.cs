using PRN231.Models;
using PRN231.Repositories.Interfaces;

namespace PRN231.Repositories.Implementations
{
    public class ModeratorLogRepository : GenericRepository<ModeratorLog>, IModeratorLogRepository
    {
        public ModeratorLogRepository(AppDbContext context) : base(context)
        {
        }
    }
}
