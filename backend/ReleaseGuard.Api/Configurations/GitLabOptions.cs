namespace ReleaseGuard.Api.Configurations;

public class GitLabOptions
{
    public string BaseUrl { get; set; } = "https://gitlab.com";
    public string Token { get; set; } = string.Empty;
    public string ProjectPath { get; set; } = string.Empty;
    public bool UseDemoMode { get; set; } = true;
}