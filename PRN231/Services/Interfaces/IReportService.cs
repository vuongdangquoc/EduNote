using PRN231.DTOs.Report;
using PRN231.Models;

namespace PRN231.Services.Interfaces
{
    public interface IReportService : IGenericService<Report>
    {
		Task<Report?> GetByReportIdAsync(Guid id);
		Task<List<Report>> GetAllReportAsync();
        bool AddSystemReport(ReportCreateDto reportDto);
		Task<SystemErrorListResponse> GetFilterSystemErrorsAsync(SystemErrorFilterRequest filter);
        Task<List<ManageUserReportDTO>> GetContentReportsAsync();
    }
}
