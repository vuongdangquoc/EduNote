using Microsoft.EntityFrameworkCore;
using PRN231.DTOs.Report;
using PRN231.Models;
using PRN231.Models.Enums;
using PRN231.Repositories.Interfaces;
using PRN231.Services.Interfaces;

namespace PRN231.Services.Implementations
{
    public class ReportService : GenericService<Report>, IReportService
    {
        private readonly IReportRepository _reportRepository;
        public ReportService(IReportRepository repository) : base(repository)
        {
            _reportRepository = repository;
        }

        public async Task<Report?> GetByReportIdAsync(Guid id)
        {
            return await _reportRepository.GetByReportIdAsync(id);
        }

        public async Task<List<Report>> GetAllReportAsync()
        {
            return await _reportRepository.GetAllReportAsync();
        }

        public bool AddSystemReport(ReportCreateDto reportDto)
        {
            Report report = new Report();
            report.UserId = reportDto.TargetId;
            report.ReportType = ReportType.SystemError;
            report.Description = reportDto.Description;
            return _reportRepository.AddSystemReport(report);
        }
        public async Task<SystemErrorListResponse> GetFilterSystemErrorsAsync(SystemErrorFilterRequest filter)
        {
            var response = new SystemErrorListResponse();

            var query = _reportRepository.GetAllSystemErrorReports();

            // Search theo Description ho?c UserName
            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                var search = filter.Search.ToLower();
                query = query.Where(r =>
                    r.Description.ToLower().Contains(search) ||
                    r.User.Username.ToLower().Contains(search));
            }

            // Filter theo tr?ng thái
            if (filter.Status.HasValue)
            {
                query = query.Where(r => r.StatusCode == filter.Status.Value);
            }

            var totalCount = await query.CountAsync();

            var reports = await query
                .OrderByDescending(r => r.CreatedAt)
                .Skip((filter.Page - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .ToListAsync();

            response.TotalCount = totalCount;
            response.Items = reports.Select(r => new SystemErrorResponseDTO
            {
                Id = r.Id,
                UserName = r.User.Username,
                ModeratorName = r.Moderator?.Username,
                Description = r.Description,
                StatusCode = r.StatusCode,
                ModeratorNote = r.ModeratorNote,
                CreatedAt = r.CreatedAt
            }).ToList();

            return response;
        }

        public async Task<List<ManageUserReportDTO>> GetContentReportsAsync()
        {
            List<Report> reports = await _reportRepository.GetContentReportsAsync();
            List<ManageUserReportDTO> reportDTOs = reports.Select(r =>
            {
                Guid contentId = Guid.Empty;
                string contentTitle = string.Empty;
                bool isDocument = r.DocumentId.HasValue;
                if (isDocument)
                {
                    contentId = r.DocumentId.Value;
                    contentTitle = r.Document.Title;
                }
                else
                {
                    contentId = r.FlashcardSetId.Value;
                    contentTitle = r.FlashcardSet.Title;
                }
                return new ManageUserReportDTO
                {
                    UserId = r.UserId,
                    Username = r.User.Username,
                    UserViolationCount = r.User.ReportViolationCount,
                    IsDocument = isDocument,
                    ContentId = contentId,
                    ContentTitle = contentTitle,
                    ReportId = r.Id,
                    Description = r.Description,
                    StatusCode = r.StatusCode,
                };
            }).ToList();

            return reportDTOs;
        }
    }
}