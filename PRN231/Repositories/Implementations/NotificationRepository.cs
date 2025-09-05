using Microsoft.EntityFrameworkCore;
using PRN231.Models;
using PRN231.Repositories.Interfaces;

namespace PRN231.Repositories.Implementations
{
    public class NotificationRepository : GenericRepository<Notification>, INotificationRepository
    {

        public NotificationRepository(AppDbContext context) : base(context)
        {
        }

        public async Task AddAsync(Notification notification)
        {
            await _context.Set<Notification>().AddAsync(notification);
            await _context.SaveChangesAsync();
        }
    }
}
