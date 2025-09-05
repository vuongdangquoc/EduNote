using System.ComponentModel.DataAnnotations;

namespace PRN231.DTOs.AppUser
{
	public class CreateModeratorDto
	{
		[Required]
		[MaxLength(50)]
		public string Username { get; set; }

		[Required]
		[MaxLength(100)]
		[EmailAddress]
		public string Email { get; set; }

		[Required]
		[MaxLength(256)]
		public string Password { get; set; }
	}
}
