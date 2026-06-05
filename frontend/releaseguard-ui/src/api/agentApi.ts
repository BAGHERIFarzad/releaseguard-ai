import axios from "axios";
import type {
  AnalyzeReleaseRequest,
  GitLabIssueCreateRequest,
  ReleaseAnalysisReport,
} from "../types/release";

const API_BASE_URL =
  import.meta.env.VITE_API_BASE_URL || "http://localhost:5086";

export async function analyzeRelease(
  request: AnalyzeReleaseRequest
): Promise<ReleaseAnalysisReport> {
  const response = await axios.post<ReleaseAnalysisReport>(
    `${API_BASE_URL}/api/Agent/analyze-release`,
    request
  );

  return response.data;
}

export async function createGitLabIssue(
  request: GitLabIssueCreateRequest
): Promise<unknown> {
  const response = await axios.post(
    `${API_BASE_URL}/api/GitLab/create-issue`,
    request
  );

  return response.data;
}

export async function getReports(): Promise<ReleaseAnalysisReport[]> {
  const response = await axios.get<ReleaseAnalysisReport[]>(
    `${API_BASE_URL}/api/Reports`
  );

  return response.data;
}

export async function getReportById(
  id: string
): Promise<ReleaseAnalysisReport> {
  const response = await axios.get<ReleaseAnalysisReport>(
    `${API_BASE_URL}/api/Reports/${id}`
  );

  return response.data;
}