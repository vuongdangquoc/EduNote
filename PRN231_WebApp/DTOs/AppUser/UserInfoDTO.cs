
using System.ComponentModel.DataAnnotations;

namespace PRN231_WebApp.DTOs.AppUser
{
    public class UserInfoDTO
    {
        public Guid Id { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }

        public string? BankAccount { get; set; }
    }

    
}
