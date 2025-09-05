using PRN231.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace PRN231.DTOs.RevenueShare
{
	public class UpdateRevenueShareDto
	{
		[Required]
		public StatusCode StatusCode { get; set; }

		public DateTime? PaidAt { get; set; }
	}
}
