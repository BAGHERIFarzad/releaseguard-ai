using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;
using ReleaseGuard.Api.Configurations;
using ReleaseGuard.Api.Models;
using System.Text.Json.Serialization;

namespace ReleaseGuard.Api.Services;

public class GitLabActionService
{
    private readonly HttpClient _httpClient;
    private readonly GitLabOptions _options;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true
    };

    public GitLabActionService(
        HttpClient httpClient,
        IOptions<GitLabOptions> options)
    {
        _httpClient = httpClient;
        _options = options.Value;
    }

    public async Task<GitLabIssueCreateResponse> CreateIssueAsync(
        GitLabIssueCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.UseDemoMode)
        {
            return CreateDemoIssue(request);
        }

        if (string.IsNullOrWhiteSpace(_options.Token))
        {
            throw new InvalidOperationException(
                "GitLab token is missing. Add it with dotnet user-secrets set \"GitLab:Token\" \"YOUR_TOKEN\"."
            );
        }

        var projectPath = !string.IsNullOrWhiteSpace(request.ProjectPath)
            ? request.ProjectPath
            : _options.ProjectPath;

        if (string.IsNullOrWhiteSpace(projectPath))
        {
            throw new InvalidOperationException(
                "GitLab project path is missing. Add GitLab:ProjectPath in user-secrets or send projectPath in the request."
            );
        }

        var encodedProjectPath = Uri.EscapeDataString(projectPath);

        var url =
            $"{_options.BaseUrl.TrimEnd('/')}/api/v4/projects/{encodedProjectPath}/issues";

        var labels = request.Labels?.Any() == true
            ? string.Join(",", request.Labels)
            : "release-risk,ai-agent,needs-review";

        var payload = new
        {
            title = request.Title,
            description = request.Description,
            labels
        };

        var json = JsonSerializer.Serialize(payload, JsonOptions);

        using var httpRequest = new HttpRequestMessage(HttpMethod.Post, url)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json")
        };

        httpRequest.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", _options.Token);

        using var response = await _httpClient.SendAsync(
            httpRequest,
            cancellationToken
        );

        var responseBody = await response.Content.ReadAsStringAsync(
            cancellationToken
        );

        if (!response.IsSuccessStatusCode)
        {
            throw new InvalidOperationException(
                $"GitLab issue creation failed with status {(int)response.StatusCode}: {responseBody}"
            );
        }

        var gitLabIssue = JsonSerializer.Deserialize<GitLabIssueApiResponse>(
            responseBody,
            JsonOptions
        );

        return new GitLabIssueCreateResponse
        {
            Success = true,
            Mode = "GitLab API",
            Message = "GitLab issue created successfully.",
            IssueId = gitLabIssue?.Id,
            IssueIid = gitLabIssue?.Iid,
            IssueUrl = gitLabIssue?.WebUrl,
            Title = gitLabIssue?.Title ?? request.Title,
            CreatedAtUtc = DateTime.UtcNow
        };
    }

    private static GitLabIssueCreateResponse CreateDemoIssue(
        GitLabIssueCreateRequest request)
    {
        return new GitLabIssueCreateResponse
        {
            Success = true,
            Mode = "Demo",
            Message = "GitLab issue creation simulated successfully.",
            IssueId = Random.Shared.Next(1000, 9999),
            IssueIid = Random.Shared.Next(1, 99),
            IssueUrl = "https://gitlab.com/demo/releaseguard-demo-api/-/issues/demo",
            Title = request.Title,
            CreatedAtUtc = DateTime.UtcNow
        };
    }

    private sealed class GitLabIssueApiResponse
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("iid")]
        public int Iid { get; set; }

        [JsonPropertyName("title")]
        public string Title { get; set; } = string.Empty;

        [JsonPropertyName("web_url")]
        public string WebUrl { get; set; } = string.Empty;
    }
}