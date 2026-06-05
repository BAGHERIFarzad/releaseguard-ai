namespace ReleaseGuard.Api.Models;

public class GitLabIssueDraft
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Priority { get; set; } = "High";
    public List<string> Labels { get; set; } = new();
}