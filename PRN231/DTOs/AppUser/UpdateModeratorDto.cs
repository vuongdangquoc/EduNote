using PRN231.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace PRN231.DTOs.AppUser
{
	public class UpdateModeratorDto
	{
		[Required]
		public bool IsActive { get; set; }
	}
}
