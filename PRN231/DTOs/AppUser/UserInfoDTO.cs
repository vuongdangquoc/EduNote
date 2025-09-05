using PRN231.DTOs.Document;
using System.ComponentModel.DataAnnotations;

namespace PRN231.DTOs.AppUser
{
    public class UserInfoDTO
    {
        public Guid Id { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }

        public string? BankAccount { get; set; }
    }

    public static class UserExtensions
    {
        public static UserInfoDTO ToResponseDTO(this Models.AppUser user)
        {
            return new UserInfoDTO
            {
                Id  = user.Id,
                Username = user.Username,
                Email = user.Email,
                BankAccount = user.BankAccount,
            };
        }
    }
}
