namespace ReleaseGuard.Api.Models;

public class RiskFactor
{
    public string Title { get; set; } = string.Empty;
    public string Severity { get; set; } = string.Empty;
    public string Evidence { get; set; } = string.Empty;
    public string Recommendation { get; set; } = string.Empty;
}