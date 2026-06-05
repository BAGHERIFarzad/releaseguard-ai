using Microsoft.AspNetCore.Mvc;
using ReleaseGuard.Api.Models;
using ReleaseGuard.Api.Services;

namespace ReleaseGuard.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AgentController : ControllerBase
{
    private readonly ReleaseAnalysisService _releaseAnalysisService;

    public AgentController(ReleaseAnalysisService releaseAnalysisService)
    {
        _releaseAnalysisService = releaseAnalysisService;
    }

    [HttpPost("analyze-release")]
    public async Task<ActionResult<ReleaseAnalysisReport>> AnalyzeRelease(
        [FromBody] AnalyzeReleaseRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.ReleaseVersion))
        {
            return BadRequest("Release version is required.");
        }

        try
        {
            var report = await _releaseAnalysisService.AnalyzeReleaseAsync(
                request,
                cancellationToken
            );

            return Ok(report);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new
            {
                message = ex.Message
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                message = "Unexpected error during release analysis.",
                detail = ex.Message
            });
        }
    }
}