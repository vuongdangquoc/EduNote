using PRN231.Models;
using PRN231.Repositories.Implementations;
using PRN231.Repositories.Interfaces;
using PRN231.Services.Interfaces;

namespace PRN231.Services.Implementations
{
    public class NotificationService : GenericService<Notification>, INotificationService
    {
        private readonly INotificationRepository _notificationRepository;

        public NotificationService(INotificationRepository repository) : base(repository)
        {
            _notificationRepository = repository;
        }

        public async Task AddAsync(Notification notification)
        {
            if (notification == null)
            {
                throw new ArgumentNullException(nameof(notification));
            }

            await _notificationRepository.AddAsync(notification);
        }
    }
}