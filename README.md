# ReleaseGuard AI

ReleaseGuard AI is an agentic release safety copilot built for the Google Cloud Rapid Agent Hackathon.

It helps software teams review release readiness before deployment. Instead of simply answering questions, the agent inspects release context, analyzes risks, generates a structured release safety report, and prepares actionable GitLab issues under human approval.

## Tagline

**Ship faster without shipping blindly.**

## Project Summary

ReleaseGuard AI turns a release request into a multi-step agent workflow:

1. The user submits a release version, repository URL, and release goal.
2. The backend routes the request either to demo mode or Gemini live analysis.
3. Gemini generates a structured release safety report.
4. The frontend displays a risk score, executive summary, risk factors, recommended actions, and agent timeline.
5. The user reviews the GitLab issue draft.
6. After human approval, the backend creates a real GitLab issue.

## Core Features

- Gemini-powered release analysis
- Demo/mock mode for reliable judging
- ASP.NET Core Web API backend
- React + TypeScript frontend
- Tailwind CSS dashboard UI
- Release risk scoring
- Agent execution timeline
- Report history
- GitLab issue draft generation
- Real GitLab issue creation after human approval
- Human-in-the-loop approval flow

## Tech Stack

### Frontend

- React
- TypeScript
- Vite
- Tailwind CSS
- Axios
- Lucide React
- Framer Motion

### Backend

- ASP.NET Core Web API
- C#
- HttpClientFactory
- Swagger / Swashbuckle
- Gemini REST API integration
- GitLab API action layer
- In-memory report history
- User Secrets for local API keys

### AI / Cloud / Partner Layer

- Gemini for reasoning and structured JSON generation
- Google Cloud Agent Builder / Agent Platform architecture planned for orchestration
- GitLab partner action layer for issue creation
- GitLab MCP-ready service abstraction for future extension

## Project Structure

```txt
ReleaseGuard AI/
├── backend/
│   └── ReleaseGuard.Api/
│       ├── Configurations/
│       │   ├── GeminiOptions.cs
│       │   └── GitLabOptions.cs
│       ├── Controllers/
│       │   ├── AgentController.cs
│       │   ├── GitLabController.cs
│       │   └── ReportsController.cs
│       ├── Models/
│       │   ├── AnalyzeReleaseRequest.cs
│       │   ├── ReleaseAnalysisReport.cs
│       │   ├── RiskFactor.cs
│       │   ├── RecommendedAction.cs
│       │   ├── GitLabIssueDraft.cs
│       │   ├── GitLabIssueCreateRequest.cs
│       │   ├── GitLabIssueCreateResponse.cs
│       │   └── AgentStep.cs
│       ├── Services/
│       │   ├── DemoDataService.cs
│       │   ├── GeminiAgentService.cs
│       │   ├── GitLabActionService.cs
│       │   ├── ReleaseAnalysisService.cs
│       │   └── ReportService.cs
│       ├── Program.cs
│       └── appsettings.json
│
├── frontend/
│   └── releaseguard-ui/
│       ├── src/
│       │   ├── api/
│       │   │   └── agentApi.ts
│       │   ├── components/
│       │   │   ├── AgentExecutionPanel.tsx
│       │   │   ├── AgentTimeline.tsx
│       │   │   ├── GitLabIssuePreview.tsx
│       │   │   ├── RecommendedActions.tsx
│       │   │   ├── ReleaseForm.tsx
│       │   │   ├── ReportHistory.tsx
│       │   │   ├── RiskFactors.tsx
│       │   │   └── RiskScoreCard.tsx
│       │   ├── pages/
│       │   │   └── Dashboard.tsx
│       │   ├── types/
│       │   │   └── release.ts
│       │   ├── App.tsx
│       │   └── index.css
│       └── package.json
│
├── docs/
│   ├── architecture.md
│   ├── setup.md
│   ├── api-reference.md
│   ├── demo-script.md
│   ├── judging-strategy.md
│   ├── submission.md
│   └── deployment.md
│
├── LICENSE
├── README.md
└── .gitignore
```

## Local Setup

### Backend

```bash
cd backend/ReleaseGuard.Api
dotnet restore
dotnet run
```

Swagger runs at:

```txt
http://localhost:5086/swagger/index.html
```

### Frontend

```bash
cd frontend/releaseguard-ui
npm install
npm run dev
```

Frontend runs at:

```txt
http://localhost:5173
```

## Local Secrets

Do not commit real secrets to GitHub. Use .NET user-secrets locally:

```bash
cd backend/ReleaseGuard.Api

dotnet user-secrets init

dotnet user-secrets set "Gemini:ApiKey" "YOUR_GEMINI_API_KEY"
dotnet user-secrets set "GitLab:Token" "YOUR_GITLAB_TOKEN"
dotnet user-secrets set "GitLab:ProjectPath" "farzadbagheri33-group/releaseguard-demo-api"
```

Verify:

```bash
dotnet user-secrets list
```

## Demo Flow

1. Open the React dashboard.
2. Keep demo mode checked to show mock data.
3. Uncheck demo mode to run Gemini live analysis.
4. Review the risk score and agent timeline.
5. Approve the GitLab issue draft.
6. Open the real GitLab issue created by the app.

## Live Demo

Frontend:
https://releaseguard-ai.vercel.app/

Backend:
https://releaseguard-api.onrender.com/

## License

This project is released under the MIT License.
