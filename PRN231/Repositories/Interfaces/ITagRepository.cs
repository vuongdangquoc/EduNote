using PRN231.Models;

namespace PRN231.Repositories.Interfaces
{
    public interface ITagRepository : IGenericRepository<Tag>
    {
        Task<Tag?> GetByNameAsync(string name);
        Task<List<Tag>> GetByNamesAsync(List<string> tagNames);

    }
}
