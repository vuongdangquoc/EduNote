using PRN231.Models.Enums;

namespace PRN231.DTOs.Moderator
{
	public class ModeratorFilterRequest
	{
		public string? Search { get; set; }   // tìm theo Username / Email
		public bool? IsActive { get; set; }  // lọc trạng thái hoạt động
		public int Page { get; set; } = 1;   // phân trang
		public int PageSize { get; set; } = 10;
	}

}
