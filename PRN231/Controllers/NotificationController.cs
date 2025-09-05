using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PRN231.Models;
using PRN231.Repositories.Interfaces;

namespace PRN231.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NotificationController : ControllerBase
    {
        private readonly IGenericRepository<Notification> genericRepository;
    }
}
