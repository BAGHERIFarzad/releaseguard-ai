namespace ReleaseGuard.Api.Models;

public class RecommendedAction
{
    public string Title { get; set; } = string.Empty;
    public string Priority { get; set; } = string.Empty;
    public string OwnerSuggestion { get; set; } = string.Empty;
    public bool RequiresHumanApproval { get; set; } = true;
}