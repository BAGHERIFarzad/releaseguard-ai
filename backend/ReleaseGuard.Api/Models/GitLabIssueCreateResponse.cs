namespace ReleaseGuard.Api.Models;

public class GitLabIssueCreateResponse
{
    public bool Success { get; set; }
    public string Mode { get; set; } = "Demo";
    public string Message { get; set; } = string.Empty;

    public int? IssueId { get; set; }
    public int? IssueIid { get; set; }

    public string? IssueUrl { get; set; }
    public string? Title { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}