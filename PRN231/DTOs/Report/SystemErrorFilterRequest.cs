using PRN231.Models.Enums;

namespace PRN231.DTOs.Report
{
	public class SystemErrorFilterRequest
	{
		public string? Search { get; set; }      // tìm theo Description hoặc UserName
		public StatusCode? Status { get; set; }  // lọc theo trạng thái Pending/Approved/Rejected
		public int Page { get; set; } = 1;
		public int PageSize { get; set; } = 10;
	}
}
