using PRN231.Models;

namespace PRN231.Repositories.Interfaces
{
    public interface IReportRepository : IGenericRepository<Report>
    {
		Task<Report?> GetByReportIdAsync(Guid id);
		Task<List<Report>> GetAllReportAsync();
        bool AddSystemReport(Report report);
    
		IQueryable<Report> GetAllSystemErrorReports();
        Task<List<Report>> GetContentReportsAsync();
    }
}
