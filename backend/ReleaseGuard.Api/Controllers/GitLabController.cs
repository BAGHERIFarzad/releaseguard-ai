using Microsoft.AspNetCore.Mvc;
using ReleaseGuard.Api.Models;
using ReleaseGuard.Api.Services;

namespace ReleaseGuard.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GitLabController : ControllerBase
{
    private readonly GitLabActionService _gitLabActionService;

    public GitLabController(GitLabActionService gitLabActionService)
    {
        _gitLabActionService = gitLabActionService;
    }

    [HttpPost("create-issue")]
    public async Task<ActionResult<GitLabIssueCreateResponse>> CreateIssue(
        [FromBody] GitLabIssueCreateRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
        {
            return BadRequest("Issue title is required.");
        }

        try
        {
            var result = await _gitLabActionService.CreateIssueAsync(
                request,
                cancellationToken
            );

            return Ok(result);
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
                message = "Unexpected error during GitLab issue creation.",
                detail = ex.Message
            });
        }
    }
}