using Microsoft.EntityFrameworkCore;
using PRN231.Models;
using PRN231.Models.Enums;
using PRN231.Repositories.Interfaces;

namespace PRN231.Repositories.Implementations
{
    public class ReportRepository : GenericRepository<Report>, IReportRepository
    {
        private readonly AppDbContext _context;
        public ReportRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Report?> GetByReportIdAsync(Guid id)
		{
			return await _context.Reports
				.Include(r => r.Moderator)
				.FirstOrDefaultAsync(r => r.Id == id);
		}

		public async Task<List<Report>> GetAllReportAsync()
		{
			return await _context.Reports
				.Include(r => r.Moderator)
				.ToListAsync();
		}

        public bool AddSystemReport(Report report)
        {
            try
            {
                _context.Reports.Add(report);
                int rowsAffected = _context.SaveChanges();
                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ReportRepository] ERROR: " + ex.Message);
                return false;
            }

        }
		public IQueryable<Report> GetAllSystemErrorReports()
		{
			return _context.Reports
				.Include(r => r.User)
				.Include(r => r.Moderator)
				.Where(r => r.ReportType == ReportType.SystemError);
		}

        public async Task<List<Report>> GetContentReportsAsync()
        {
            var reports = await _context.Reports.Include(r => r.User).Include(r => r.Document).Include(r => r.FlashcardSet).Where(r => r.ReportType == ReportType.Content).ToListAsync();
            return reports;
        }
    }
}
