# ReleaseGuard AI Architecture

## 1. High-Level Architecture

ReleaseGuard AI is a full-stack agentic DevOps application.

```txt
User
 │
 ▼
React Dashboard
 │
 │  POST /api/Agent/analyze-release
 │  POST /api/GitLab/create-issue
 ▼
ASP.NET Core Web API
 │
 ├── AgentController
 ├── ReportsController
 ├── GitLabController
 │
 ├── ReleaseAnalysisService
 ├── DemoDataService
 ├── GeminiAgentService
 ├── GitLabActionService
 └── ReportService
 │
 ├── Gemini API
 └── GitLab API / GitLab action layer
```

The architecture separates frontend presentation, backend orchestration, AI reasoning, GitLab action execution, and report history.

---

## 2. Frontend Architecture

The frontend is built with React, TypeScript, Vite, Tailwind CSS, Axios, Lucide icons, and Framer Motion.

### Main frontend folders

```txt
src/
├── api/
├── components/
├── pages/
├── types/
├── App.tsx
└── index.css
```

### `api/`

Contains frontend API clients.

Example:

```txt
api/agentApi.ts
```

Responsibilities:

- Call backend endpoints
- Send release analysis request
- Fetch report history
- Create GitLab issue after approval

It should not contain UI logic.

### `types/`

Contains TypeScript interfaces shared across components.

Example:

```txt
types/release.ts
```

Responsibilities:

- Define `AnalyzeReleaseRequest`
- Define `ReleaseAnalysisReport`
- Define `RiskFactor`
- Define `RecommendedAction`
- Define `GitLabIssueDraft`
- Define `AgentStep`

It should not contain functions or UI code.

### `components/`

Contains reusable UI blocks.

Important components:

```txt
ReleaseForm.tsx
RiskScoreCard.tsx
AgentExecutionPanel.tsx
AgentTimeline.tsx
RiskFactors.tsx
RecommendedActions.tsx
GitLabIssuePreview.tsx
ReportHistory.tsx
```

Responsibilities:

- Display UI sections
- Receive data through props
- Handle local UI state when needed
- Keep the dashboard modular

### `pages/`

Contains page-level views.

Example:

```txt
pages/Dashboard.tsx
```

Responsibilities:

- Hold the main page state
- Call API functions
- Coordinate child components
- Display loading and error states

---

## 3. Backend Architecture

The backend is built with ASP.NET Core Web API.

### Main backend folders

```txt
ReleaseGuard.Api/
├── Configurations/
├── Controllers/
├── Models/
├── Services/
├── Program.cs
└── appsettings.json
```

---

## 4. Controllers

Controllers expose HTTP endpoints.

They should be thin. Their job is to:

- Receive HTTP requests
- Validate basic required fields
- Call services
- Return HTTP responses

They should not contain complex business logic.

### `AgentController.cs`

Endpoint:

```txt
POST /api/Agent/analyze-release
```

Responsibilities:

- Receive an `AnalyzeReleaseRequest`
- Validate release version
- Call `ReleaseAnalysisService`
- Return a `ReleaseAnalysisReport`

### `ReportsController.cs`

Endpoints:

```txt
GET /api/Reports
GET /api/Reports/{id}
```

Responsibilities:

- Return report history
- Return a specific report by ID

### `GitLabController.cs`

Endpoint:

```txt
POST /api/GitLab/create-issue
```

Responsibilities:

- Receive a `GitLabIssueCreateRequest`
- Validate issue title
- Call `GitLabActionService`
- Return a `GitLabIssueCreateResponse`

---

## 5. Models

Models describe the data shape.

They should not contain business logic.

Important models:

```txt
AnalyzeReleaseRequest.cs
ReleaseAnalysisReport.cs
RiskFactor.cs
RecommendedAction.cs
GitLabIssueDraft.cs
GitLabIssueCreateRequest.cs
GitLabIssueCreateResponse.cs
AgentStep.cs
```

### `AnalyzeReleaseRequest`

Represents the user request.

Fields:

- `ProjectName`
- `RepositoryUrl`
- `ReleaseVersion`
- `ReleaseGoal`
- `UseDemoMode`

### `ReleaseAnalysisReport`

Represents the final report returned to the frontend.

Fields:

- `Id`
- `ProjectName`
- `RepositoryUrl`
- `ReleaseVersion`
- `RiskScore`
- `RiskLevel`
- `ExecutiveSummary`
- `RiskFactors`
- `RecommendedActions`
- `GitLabIssueDraft`
- `AgentSteps`
- `AnalysisMode`
- `AgentProvider`
- `CreatedAtUtc`

### `GitLabIssueCreateRequest`

Represents the request to create an issue after human approval.

Fields:

- `ProjectName`
- `RepositoryUrl`
- `ProjectPath`
- `Title`
- `Description`
- `Priority`
- `Labels`
- `UseDemoMode`

### `GitLabIssueCreateResponse`

Represents the result of issue creation.

Fields:

- `Success`
- `Mode`
- `Message`
- `IssueId`
- `IssueIid`
- `IssueUrl`
- `Title`
- `CreatedAtUtc`

---

## 6. Services

Services contain the real logic.

### `ReleaseAnalysisService.cs`

Main orchestration service.

Responsibilities:

- Decide whether to use demo mode or Gemini mode
- Call `DemoDataService` or `GeminiAgentService`
- Save the report in `ReportService`
- Return the final report

### `DemoDataService.cs`

Creates a reliable mock report.

Responsibilities:

- Return a predictable report for judging/demo mode
- Simulate release risk detection
- Make the app usable even without external API keys

### `GeminiAgentService.cs`

Calls Gemini and parses structured JSON.

Responsibilities:

- Build a release analysis prompt
- Call Gemini REST API
- Request JSON output
- Parse the response into `ReleaseAnalysisReport`
- Mark the report as `AnalysisMode = Gemini`

### `GitLabActionService.cs`

Creates GitLab issues.

Responsibilities:

- If `UseDemoMode = true`, simulate issue creation
- If `UseDemoMode = false`, call GitLab API
- Use the GitLab token from user-secrets/configuration
- Return the real GitLab issue URL

### `ReportService.cs`

Stores report history in memory.

Responsibilities:

- Save reports
- Return all reports
- Return report by ID

Current limitation:

- Report history resets when the backend restarts

Future improvement:

- Replace in-memory list with SQLite, MongoDB, or cloud database

---

## 7. Configurations

Configuration classes map `appsettings.json` and user-secrets to strongly typed C# objects.

### `GeminiOptions.cs`

Fields:

- `ApiKey`
- `BaseUrl`
- `Model`

### `GitLabOptions.cs`

Fields:

- `BaseUrl`
- `Token`
- `ProjectPath`
- `UseDemoMode`

Why use configuration classes?

- Cleaner code
- No hardcoded secrets
- Easier deployment
- Easier switching between local/demo/production modes

---

## 8. Program.cs

`Program.cs` configures the ASP.NET Core application.

Responsibilities:

- Register controllers
- Register configuration options
- Register services for dependency injection
- Register `HttpClient` services
- Enable Swagger
- Configure CORS for React frontend
- Map API controllers

Important registrations:

```csharp
builder.Services.Configure<GeminiOptions>(
    builder.Configuration.GetSection("Gemini")
);

builder.Services.Configure<GitLabOptions>(
    builder.Configuration.GetSection("GitLab")
);

builder.Services.AddHttpClient<GeminiAgentService>();
builder.Services.AddHttpClient<GitLabActionService>();
```

---

## 9. Agent Workflow

```txt
1. User enters release information
2. Frontend sends request to backend
3. Backend checks UseDemoMode
4. Demo mode returns mock report
5. Gemini mode calls Gemini API
6. Backend saves report
7. Frontend displays risk report
8. User reviews GitLab issue draft
9. User approves action
10. Backend creates GitLab issue
11. Frontend shows issue URL
```

---

## 10. Why This Architecture Is Good for the Hackathon

- Clear separation of responsibilities
- Easy to explain in a 3-minute demo
- Works with or without external API keys
- Shows real agentic behavior
- Preserves human approval before action
- Demonstrates meaningful GitLab action
- Can be extended to GitLab MCP / Google Cloud Agent Builder orchestration
