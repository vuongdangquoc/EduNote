using PRN231.Models;

namespace PRN231.Repositories.Interfaces
{
    public interface INotificationRepository : IGenericRepository<Notification>
    {
        Task AddAsync(Notification notification);
    }
}
