using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;
using ReleaseGuard.Api.Configurations;
using ReleaseGuard.Api.Models;

namespace ReleaseGuard.Api.Services;

public class GeminiAgentService
{
    private readonly HttpClient _httpClient;
    private readonly GeminiOptions _options;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true
    };

    public GeminiAgentService(
        HttpClient httpClient,
        IOptions<GeminiOptions> options)
    {
        _httpClient = httpClient;
        _options = options.Value;
    }

    public async Task<ReleaseAnalysisReport> AnalyzeReleaseAsync(
        AnalyzeReleaseRequest request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(_options.ApiKey))
        {
            throw new InvalidOperationException(
                "Gemini API key is missing. Add it with dotnet user-secrets or environment variables."
            );
        }

        var prompt = BuildPrompt(request);

        var geminiRequest = new GeminiGenerateContentRequest
        {
            Contents =
            [
                new GeminiContent
                {
                    Parts =
                    [
                        new GeminiPart
                        {
                            Text = prompt
                        }
                    ]
                }
            ],
            GenerationConfig = new GeminiGenerationConfig
            {
                Temperature = 0.2,
                ResponseMimeType = "application/json"
            }
        };

        var url =
            $"{_options.BaseUrl}/models/{_options.Model}:generateContent?key={Uri.EscapeDataString(_options.ApiKey)}";

        var json = JsonSerializer.Serialize(geminiRequest, JsonOptions);

        using var httpRequest = new HttpRequestMessage(HttpMethod.Post, url)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json")
        };

        using var response = await _httpClient.SendAsync(httpRequest, cancellationToken);

        var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            throw new InvalidOperationException(
                $"Gemini API call failed with status {(int)response.StatusCode}: {responseBody}"
            );
        }

        var geminiResponse =
            JsonSerializer.Deserialize<GeminiGenerateContentResponse>(
                responseBody,
                JsonOptions
            );

        var generatedText = geminiResponse?
            .Candidates?
            .FirstOrDefault()?
            .Content?
            .Parts?
            .FirstOrDefault()?
            .Text;

        if (string.IsNullOrWhiteSpace(generatedText))
        {
            throw new InvalidOperationException(
                "Gemini returned an empty response."
            );
        }

        var report =
            JsonSerializer.Deserialize<ReleaseAnalysisReport>(
                generatedText,
                JsonOptions
            );

        if (report is null)
        {
            throw new InvalidOperationException(
                "Could not parse Gemini response as ReleaseAnalysisReport."
            );
        }

        report.Id = Guid.NewGuid();
        report.ProjectName = request.ProjectName;
        report.RepositoryUrl = request.RepositoryUrl;
        report.ReleaseVersion = request.ReleaseVersion;
        report.AnalysisMode = "Gemini";
        report.AgentProvider = $"Gemini API - {_options.Model}";
        report.CreatedAtUtc = DateTime.UtcNow;

        return report;
    }

    private static string BuildPrompt(AnalyzeReleaseRequest request)
    {
        return $$"""
You are ReleaseGuard AI, an agentic release safety copilot.

Your mission:
Analyze the following software release and return a strict JSON object matching the ReleaseAnalysisReport schema.

Project name:
{{request.ProjectName}}

Repository URL:
{{request.RepositoryUrl}}

Release version:
{{request.ReleaseVersion}}

Release goal:
{{request.ReleaseGoal}}

Context:
This is a hackathon project. If live GitLab MCP data is not available, infer realistic release risks from the release goal and repository context.

You must return ONLY valid JSON.
Do not include markdown.
Do not include explanations outside JSON.

Required JSON shape:

{
  "projectName": "string",
  "repositoryUrl": "string",
  "releaseVersion": "string",
  "riskScore": 0,
  "riskLevel": "Low | Medium | High | Critical",
  "executiveSummary": "string",
  "riskFactors": [
    {
      "title": "string",
      "severity": "Low | Medium | High | Critical",
      "evidence": "string",
      "recommendation": "string"
    }
  ],
  "recommendedActions": [
    {
      "title": "string",
      "priority": "Low | Medium | High | Critical",
      "ownerSuggestion": "string",
      "requiresHumanApproval": true
    }
  ],
  "gitLabIssueDraft": {
    "title": "string",
    "description": "string",
    "priority": "Low | Medium | High | Critical",
    "labels": ["release-risk", "ai-agent", "needs-review"]
  },
  "agentSteps": [
    {
      "order": 1,
      "name": "string",
      "status": "Completed",
      "details": "string"
    }
  ]
}

Rules:
- riskScore must be between 0 and 100.
- Make the report useful for a tech lead.
- Mention human approval before any GitLab action.
- Include at least 4 agentSteps.
- Include at least 3 riskFactors.
- Include at least 3 recommendedActions.
""";
    }

    private sealed class GeminiGenerateContentRequest
    {
        public List<GeminiContent> Contents { get; set; } = new();
        public GeminiGenerationConfig GenerationConfig { get; set; } = new();
    }

    private sealed class GeminiContent
    {
        public List<GeminiPart> Parts { get; set; } = new();
    }

    private sealed class GeminiPart
    {
        public string Text { get; set; } = string.Empty;
    }

    private sealed class GeminiGenerationConfig
    {
        public double Temperature { get; set; }
        public string ResponseMimeType { get; set; } = "application/json";
    }

    private sealed class GeminiGenerateContentResponse
    {
        public List<GeminiCandidate>? Candidates { get; set; }
    }

    private sealed class GeminiCandidate
    {
        public GeminiContentResponse? Content { get; set; }
    }

    private sealed class GeminiContentResponse
    {
        public List<GeminiPartResponse>? Parts { get; set; }
    }

    private sealed class GeminiPartResponse
    {
        public string? Text { get; set; }
    }
}