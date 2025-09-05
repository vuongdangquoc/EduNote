using Microsoft.EntityFrameworkCore;
using PRN231.Models;
using PRN231.Repositories.Interfaces;

namespace PRN231.Repositories.Implementations
{
    public class TagRepository : GenericRepository<Tag>, ITagRepository
    {
        public TagRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<Tag?> GetByNameAsync(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return null;
            }
            return await _context.Tags.FirstOrDefaultAsync(t => t.Name.Equals(name));
        }

        public async Task<List<Tag>> GetByNamesAsync(List<string> tagNames)
        {
            return await _context.Tags.AsNoTracking()
                .Where(t => tagNames.Contains(t.Name))
                .ToListAsync();
        }

        public override async Task AddRangeAsync(IEnumerable<Tag> entities, CancellationToken cancellationToken = default)
        {
            if (entities == null || !entities.Any()) throw new ArgumentNullException(nameof(entities));
            await _dbSet.AddRangeAsync(entities, cancellationToken);
            
        }
    }
}
