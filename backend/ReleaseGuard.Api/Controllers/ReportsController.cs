using Microsoft.AspNetCore.Mvc;
using ReleaseGuard.Api.Models;
using ReleaseGuard.Api.Services;

namespace ReleaseGuard.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReportsController : ControllerBase
{
    private readonly ReportService _reportService;

    public ReportsController(ReportService reportService)
    {
        _reportService = reportService;
    }

    [HttpGet]
    public ActionResult<List<ReleaseAnalysisReport>> GetReports()
    {
        return Ok(_reportService.GetAll());
    }

    [HttpGet("{id:guid}")]
    public ActionResult<ReleaseAnalysisReport> GetReportById(Guid id)
    {
        var report = _reportService.GetById(id);

        if (report is null)
        {
            return NotFound();
        }

        return Ok(report);
    }
}