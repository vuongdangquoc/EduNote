using System.ComponentModel.DataAnnotations;

namespace PRN231.DTOs.RevenueShare
{
	public class CreateRevenueShareDto
	{
		[Required]
		public Guid DocumentId { get; set; }

		public Guid? UserId { get; set; }

		[Required]
		public decimal Amount { get; set; }
	}
}
