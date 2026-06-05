# ReleaseGuard AI API Reference

Backend base URL:

```txt
http://localhost:5086
```

Swagger:

```txt
http://localhost:5086/swagger/index.html
```

---

## 1. Analyze Release

```txt
POST /api/Agent/analyze-release
```

### Request

```json
{
  "projectName": "ReleaseGuard Demo API",
  "repositoryUrl": "https://gitlab.com/farzadbagheri33-group/releaseguard-demo-api",
  "releaseVersion": "v1.2.0",
  "releaseGoal": "Analyze release v1.2.0. It includes authentication changes, payment webhook changes, one failing integration test, no rollback plan, and one open high-priority issue.",
  "useDemoMode": false
}
```

### Response

```json
{
  "id": "guid",
  "projectName": "ReleaseGuard Demo API",
  "repositoryUrl": "https://gitlab.com/farzadbagheri33-group/releaseguard-demo-api",
  "releaseVersion": "v1.2.0",
  "analysisMode": "Gemini",
  "agentProvider": "Gemini API - gemini-2.5-flash",
  "riskScore": 85,
  "riskLevel": "Critical",
  "executiveSummary": "...",
  "riskFactors": [],
  "recommendedActions": [],
  "gitLabIssueDraft": {},
  "agentSteps": [],
  "createdAtUtc": "2026-06-01T12:53:32Z"
}
```

### Notes

- `useDemoMode: true` returns mock report data.
- `useDemoMode: false` calls Gemini.
- The frontend uses this endpoint when the user clicks **Analyze Release**.

---

## 2. Get Reports

```txt
GET /api/Reports
```

### Response

```json
[
  {
    "id": "guid",
    "projectName": "ReleaseGuard Demo API",
    "releaseVersion": "v1.2.0",
    "analysisMode": "Gemini",
    "riskScore": 85,
    "riskLevel": "Critical"
  }
]
```

### Notes

- Report history is currently stored in memory.
- History resets when the backend restarts.

---

## 3. Get Report By ID

```txt
GET /api/Reports/{id}
```

### Response

```json
{
  "id": "guid",
  "projectName": "ReleaseGuard Demo API",
  "releaseVersion": "v1.2.0",
  "riskScore": 85,
  "riskLevel": "Critical"
}
```

---

## 4. Create GitLab Issue

```txt
POST /api/GitLab/create-issue
```

### Request

```json
{
  "projectName": "ReleaseGuard Demo API",
  "repositoryUrl": "https://gitlab.com/farzadbagheri33-group/releaseguard-demo-api",
  "projectPath": "farzadbagheri33-group/releaseguard-demo-api",
  "title": "Release v1.2.0 requires risk review before deployment [Gemini]",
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

### Response

```json
{
  "success": true,
  "mode": "GitLab API",
  "message": "GitLab issue created successfully.",
  "issueId": 191859290,
  "issueIid": 3,
  "issueUrl": "https://gitlab.com/farzadbagheri33-group/releaseguard-demo-api/-/work_items/3",
  "title": "Release v1.2.0 requires risk review before deployment [Gemini]",
  "createdAtUtc": "2026-06-05T12:02:07Z"
}
```

### Notes

- `useDemoMode: true` simulates issue creation.
- `useDemoMode: false` creates a real GitLab issue.
- The frontend uses this endpoint when the user clicks **Approve and Create Issue**.
