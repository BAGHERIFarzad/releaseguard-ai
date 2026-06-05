# ReleaseGuard AI Setup Guide

This guide explains how to run ReleaseGuard AI locally.

## 1. Requirements

Install:

- .NET SDK 8 or newer
- Node.js 20 or newer
- npm
- Visual Studio Code
- Git
- GitLab account
- Gemini API key

## 2. Clone or Open Project

Open the root folder:

```txt
ReleaseGuard AI/
```

## 3. Backend Setup

Go to the backend project:

```bash
cd backend/ReleaseGuard.Api
```

Restore packages:

```bash
dotnet restore
```

Run backend:

```bash
dotnet run
```

Swagger:

```txt
http://localhost:5086/swagger/index.html
```

## 4. Backend Secrets

Initialize user secrets:

```bash
dotnet user-secrets init
```

Add Gemini API key:

```bash
dotnet user-secrets set "Gemini:ApiKey" "YOUR_GEMINI_API_KEY"
```

Add GitLab token:

```bash
dotnet user-secrets set "GitLab:Token" "YOUR_GITLAB_TOKEN"
```

Add GitLab project path:

```bash
dotnet user-secrets set "GitLab:ProjectPath" "farzadbagheri33-group/releaseguard-demo-api"
```

Verify:

```bash
dotnet user-secrets list
```

## 5. Frontend Setup

Go to the frontend project:

```bash
cd frontend/releaseguard-ui
```

Install packages:

```bash
npm install
```

Run frontend:

```bash
npm run dev
```

Frontend URL:

```txt
http://localhost:5173
```

## 6. Tailwind Version Note

This project uses Tailwind v3 because the classic setup is stable with Vite.

If Tailwind init fails, run:

```bash
npm remove tailwindcss postcss autoprefixer
npm install -D tailwindcss@3.4.17 postcss autoprefixer
npx tailwindcss init -p
```

## 7. Test Demo Mode

In Swagger:

```txt
POST /api/Agent/analyze-release
```

Body:

```json
{
  "projectName": "ReleaseGuard Demo API",
  "repositoryUrl": "https://gitlab.com/farzadbagheri33-group/releaseguard-demo-api",
  "releaseVersion": "v1.2.0",
  "releaseGoal": "Analyze this release and tell me if it is safe to deploy.",
  "useDemoMode": true
}
```

Expected:

```txt
200 OK
Risk Score: 78
Analysis Mode: Demo
```

## 8. Test Gemini Mode

Body:

```json
{
  "projectName": "ReleaseGuard Demo API",
  "repositoryUrl": "https://gitlab.com/farzadbagheri33-group/releaseguard-demo-api",
  "releaseVersion": "v1.2.0",
  "releaseGoal": "Analyze release v1.2.0. It includes authentication changes, payment webhook changes, one failing integration test, no rollback plan, and one open high-priority issue.",
  "useDemoMode": false
}
```

Expected:

```txt
200 OK
Analysis Mode: Gemini
Provider: Gemini API
```

## 9. Test GitLab Issue Creation

In Swagger:

```txt
POST /api/GitLab/create-issue
```

Body:

```json
{
  "projectName": "ReleaseGuard Demo API",
  "repositoryUrl": "https://gitlab.com/farzadbagheri33-group/releaseguard-demo-api",
  "projectPath": "farzadbagheri33-group/releaseguard-demo-api",
  "title": "Release v1.2.0 requires risk review before deployment",
  "description": "ReleaseGuard AI detected critical release risks and recommends blocking deployment until review.",
  "priority": "Critical",
  "labels": [
    "release-risk",
    "ai-agent",
    "needs-review"
  ],
  "useDemoMode": false
}
```

Expected:

```txt
200 OK
Mode: GitLab API
Issue URL returned
```

## 10. Full UI Test

1. Run backend.
2. Run frontend.
3. Open `http://localhost:5173`.
4. Check demo mode and analyze release.
5. Uncheck demo mode and analyze release with Gemini.
6. Review report.
7. Click approve and create issue.
8. Open the generated GitLab issue.
