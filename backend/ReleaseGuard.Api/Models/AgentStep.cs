namespace ReleaseGuard.Api.Models;

public class AgentStep
{
    public int Order { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Status { get; set; } = "Completed";
    public string Details { get; set; } = string.Empty;
}