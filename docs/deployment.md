# ReleaseGuard AI Deployment Guide

This document describes deployment options for the hackathon.

## Recommended Simple Deployment

### Frontend

Deploy the React frontend to:

- Vercel
- Netlify
- Firebase Hosting

### Backend

Deploy the ASP.NET Core API to:

- Render
- Google Cloud Run
- Azure App Service

For the strongest Google Cloud story, use Google Cloud Run for the backend.

---

## Environment Variables

Backend requires:

```txt
Gemini__ApiKey=YOUR_GEMINI_API_KEY
GitLab__Token=YOUR_GITLAB_TOKEN
GitLab__ProjectPath=farzadbagheri33-group/releaseguard-demo-api
```

ASP.NET Core maps double underscores to nested configuration keys.

---

## Frontend API URL

Currently frontend uses:

```ts
const API_BASE_URL = "http://localhost:5086";
```

For deployment, update it to an environment variable.

Example:

```ts
const API_BASE_URL = import.meta.env.VITE_API_BASE_URL || "http://localhost:5086";
```

Then create `.env` locally:

```txt
VITE_API_BASE_URL=http://localhost:5086
```

For production:

```txt
VITE_API_BASE_URL=https://your-backend-url.com
```

---

## CORS

Backend currently allows:

```txt
http://localhost:5173
http://localhost:5174
http://localhost:3000
```

For production, add the deployed frontend URL:

```csharp
.WithOrigins(
    "http://localhost:5173",
    "https://your-frontend-url.vercel.app"
)
```

---

## Demo Deployment Checklist

Before submitting:

```txt
[ ] Frontend deployed
[ ] Backend deployed
[ ] Gemini API key configured in backend hosting
[ ] GitLab token configured in backend hosting
[ ] GitLab project path configured
[ ] CORS updated for frontend domain
[ ] Demo mode works
[ ] Gemini mode works
[ ] GitLab issue creation works
[ ] README updated with live links
[ ] Demo video recorded
```

---

## Safe Fallback

If production secrets or GitLab action fail during judging, demo mode still allows judges to see:

- Risk score
- Risk factors
- Recommended actions
- Agent timeline
- GitLab issue draft

This fallback protects the demo experience.
