using PRN231.Models;

namespace PRN231.Services.Interfaces
{
    public interface INotificationService : IGenericService<Notification>
    {
        Task AddAsync(Notification notification);
    }
}
