namespace ReleaseGuard.Api.Models;

public class AnalyzeReleaseRequest
{
    public string ProjectName { get; set; } = string.Empty;
    public string RepositoryUrl { get; set; } = string.Empty;
    public string ReleaseVersion { get; set; } = string.Empty;
    public string ReleaseGoal { get; set; } = string.Empty;
    public bool UseDemoMode { get; set; } = true;
}