namespace ReleaseGuard.Api.Models;

public class GitLabIssueCreateRequest
{
    public string ProjectName { get; set; } = string.Empty;
    public string RepositoryUrl { get; set; } = string.Empty;

    public string? ProjectPath { get; set; }

    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    public string Priority { get; set; } = "High";
    public List<string> Labels { get; set; } = new();

    public bool UseDemoMode { get; set; } = true;
}