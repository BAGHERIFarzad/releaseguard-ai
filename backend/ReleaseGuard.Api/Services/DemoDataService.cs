using ReleaseGuard.Api.Models;

namespace ReleaseGuard.Api.Services;

public class DemoDataService
{
    public ReleaseAnalysisReport BuildDemoReport(AnalyzeReleaseRequest request)
    {
        return new ReleaseAnalysisReport
        {
            ProjectName = string.IsNullOrWhiteSpace(request.ProjectName)
                ? "ReleaseGuard Demo API"
                : request.ProjectName,

            RepositoryUrl = string.IsNullOrWhiteSpace(request.RepositoryUrl)
                ? "https://gitlab.com/demo/releaseguard-demo-api"
                : request.RepositoryUrl,

            ReleaseVersion = string.IsNullOrWhiteSpace(request.ReleaseVersion)
                ? "v1.2.0"
                : request.ReleaseVersion,

            AnalysisMode = "Demo",
            AgentProvider = "Mock Agent Data",

            RiskScore = 78,
            RiskLevel = "High",
            ExecutiveSummary =
                "This release should not be deployed yet. The agent detected a failed pipeline, authentication-sensitive changes, payment endpoint updates, one open high-priority issue, and a missing rollback plan.",

            RiskFactors = new List<RiskFactor>
            {
                new()
                {
                    Title = "Failed CI pipeline",
                    Severity = "High",
                    Evidence = "The latest integration-tests job failed.",
                    Recommendation = "Fix the failing pipeline before deployment."
                },
                new()
                {
                    Title = "Authentication-sensitive changes",
                    Severity = "High",
                    Evidence = "Recent commits modified AuthController.cs and JwtService.cs.",
                    Recommendation = "Request a security review before release."
                },
                new()
                {
                    Title = "Payment endpoint modified",
                    Severity = "High",
                    Evidence = "PaymentController.cs and StripeWebhookService.cs were changed.",
                    Recommendation = "Add or verify integration tests for payment callbacks."
                },
                new()
                {
                    Title = "Missing rollback plan",
                    Severity = "Medium",
                    Evidence = "No rollback instructions were found for this release.",
                    Recommendation = "Create a rollback checklist before approving deployment."
                },
                new()
                {
                    Title = "Open high-priority issue",
                    Severity = "Medium",
                    Evidence = "Issue found: Payment callback sometimes fails on retry.",
                    Recommendation = "Triage or resolve the issue before production deployment."
                }
            },

            RecommendedActions = new List<RecommendedAction>
            {
                new()
                {
                    Title = "Block deployment until CI pipeline passes",
                    Priority = "High",
                    OwnerSuggestion = "Backend team",
                    RequiresHumanApproval = true
                },
                new()
                {
                    Title = "Request security review for authentication changes",
                    Priority = "High",
                    OwnerSuggestion = "Security reviewer",
                    RequiresHumanApproval = true
                },
                new()
                {
                    Title = "Add payment callback integration test",
                    Priority = "High",
                    OwnerSuggestion = "Backend team",
                    RequiresHumanApproval = true
                },
                new()
                {
                    Title = "Create rollback checklist",
                    Priority = "Medium",
                    OwnerSuggestion = "Tech lead",
                    RequiresHumanApproval = true
                }
            },

            GitLabIssueDraft = new GitLabIssueDraft
            {
                Title = $"Release {request.ReleaseVersion} requires risk review before deployment",
                Description =
                    "ReleaseGuard AI detected deployment risks:\n\n" +
                    "- Failed CI pipeline\n" +
                    "- Authentication-sensitive changes\n" +
                    "- Payment endpoint modifications\n" +
                    "- Missing rollback plan\n" +
                    "- Open high-priority issue\n\n" +
                    "Recommended action: delay deployment until the listed risks are reviewed.",
                Priority = "High",
                Labels = new List<string>
                {
                    "release-risk",
                    "ai-agent",
                    "needs-review"
                }
            },

            AgentSteps = new List<AgentStep>
            {
                new()
                {
                    Order = 1,
                    Name = "Understand release goal",
                    Status = "Completed",
                    Details = "The agent identified the requested release and objective."
                },
                new()
                {
                    Order = 2,
                    Name = "Inspect GitLab context",
                    Status = "Completed",
                    Details = "The agent reviewed commits, pipeline status, and open issues."
                },
                new()
                {
                    Order = 3,
                    Name = "Detect sensitive changes",
                    Status = "Completed",
                    Details = "Authentication and payment-related files were detected."
                },
                new()
                {
                    Order = 4,
                    Name = "Score release risk",
                    Status = "Completed",
                    Details = "The release was classified as high risk with a score of 78/100."
                },
                new()
                {
                    Order = 5,
                    Name = "Prepare action plan",
                    Status = "Completed",
                    Details = "The agent generated recommended actions and a GitLab issue draft."
                }
            }
        };
    }
}