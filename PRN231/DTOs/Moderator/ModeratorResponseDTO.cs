namespace PRN231.DTOs.Moderator
{
	public class ModeratorResponseDTO
	{
		public Guid Id { get; set; }
		public string Username { get; set; }
		public string Email { get; set; }
		public bool IsActive { get; set; }
		public DateTime CreatedAt { get; set; }
	}
}
