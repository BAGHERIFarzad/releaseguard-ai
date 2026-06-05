using ReleaseGuard.Api.Models;

namespace ReleaseGuard.Api.Services;

public class ReleaseAnalysisService
{
    private readonly DemoDataService _demoDataService;
    private readonly GeminiAgentService _geminiAgentService;
    private readonly ReportService _reportService;

    public ReleaseAnalysisService(
        DemoDataService demoDataService,
        GeminiAgentService geminiAgentService,
        ReportService reportService)
    {
        _demoDataService = demoDataService;
        _geminiAgentService = geminiAgentService;
        _reportService = reportService;
    }

    public async Task<ReleaseAnalysisReport> AnalyzeReleaseAsync(
        AnalyzeReleaseRequest request,
        CancellationToken cancellationToken = default)
    {
        ReleaseAnalysisReport report;

        if (request.UseDemoMode)
        {
            report = _demoDataService.BuildDemoReport(request);
        }
        else
        {
            report = await _geminiAgentService.AnalyzeReleaseAsync(
                request,
                cancellationToken
            );
        }

        _reportService.Save(report);

        return report;
    }
}