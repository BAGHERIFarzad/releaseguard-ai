namespace ReleaseGuard.Api.Models;

public class ReleaseAnalysisReport
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string ProjectName { get; set; } = string.Empty;
    public string RepositoryUrl { get; set; } = string.Empty;
    public string ReleaseVersion { get; set; } = string.Empty;

    public int RiskScore { get; set; }
    public string RiskLevel { get; set; } = string.Empty;
    public string ExecutiveSummary { get; set; } = string.Empty;

    public List<RiskFactor> RiskFactors { get; set; } = new();
    public List<RecommendedAction> RecommendedActions { get; set; } = new();
    public GitLabIssueDraft GitLabIssueDraft { get; set; } = new();
    public List<AgentStep> AgentSteps { get; set; } = new();

    public string AnalysisMode { get; set; } = "Demo";
    public string AgentProvider { get; set; } = "DemoDataService";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}