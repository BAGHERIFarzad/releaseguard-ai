export interface AnalyzeReleaseRequest {
  projectName: string;
  repositoryUrl: string;
  releaseVersion: string;
  releaseGoal: string;
  useDemoMode: boolean;
}

export interface RiskFactor {
  title: string;
  severity: string;
  evidence: string;
  recommendation: string;
}

export interface RecommendedAction {
  title: string;
  priority: string;
  ownerSuggestion: string;
  requiresHumanApproval: boolean;
}

export interface GitLabIssueDraft {
  title: string;
  description: string;
  priority: string;
  labels: string[];
}

export interface AgentStep {
  order: number;
  name: string;
  status: string;
  details: string;
}

export interface ReleaseAnalysisReport {
  id: string;
  projectName: string;
  repositoryUrl: string;
  releaseVersion: string;
  riskScore: number;
  riskLevel: string;
  executiveSummary: string;
  riskFactors: RiskFactor[];
  recommendedActions: RecommendedAction[];
  gitLabIssueDraft: GitLabIssueDraft;
  agentSteps: AgentStep[];
  createdAtUtc: string;
  analysisMode: string;
  agentProvider: string;
}

export interface GitLabIssueCreateRequest {
  projectName: string;
  repositoryUrl: string;
  projectPath?: string;
  title: string;
  description: string;
  priority: string;
  labels: string[];
  useDemoMode: boolean;
}