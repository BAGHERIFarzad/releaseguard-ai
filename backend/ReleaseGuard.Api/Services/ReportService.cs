using ReleaseGuard.Api.Models;

namespace ReleaseGuard.Api.Services;

public class ReportService
{
    private readonly List<ReleaseAnalysisReport> _reports = new();

    public List<ReleaseAnalysisReport> GetAll()
    {
        return _reports
            .OrderByDescending(report => report.CreatedAtUtc)
            .ToList();
    }

    public ReleaseAnalysisReport? GetById(Guid id)
    {
        return _reports.FirstOrDefault(report => report.Id == id);
    }

    public ReleaseAnalysisReport Save(ReleaseAnalysisReport report)
    {
        _reports.Add(report);
        return report;
    }
}