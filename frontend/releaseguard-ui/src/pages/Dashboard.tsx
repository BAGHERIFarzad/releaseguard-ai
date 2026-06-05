import { useEffect, useState } from "react";
import { motion } from "framer-motion";
import { Bot, ShieldCheck } from "lucide-react";
import { analyzeRelease, getReports } from "../api/agentApi";
import AgentTimeline from "../components/AgentTimeline";
import GitLabIssuePreview from "../components/GitLabIssuePreview";
import RecommendedActions from "../components/RecommendedActions";
import ReleaseForm from "../components/ReleaseForm";
import ReportHistory from "../components/ReportHistory";
import RiskFactors from "../components/RiskFactors";
import RiskScoreCard from "../components/RiskScoreCard";
import AgentExecutionPanel from "../components/AgentExecutionPanel";
import type {
  AnalyzeReleaseRequest,
  ReleaseAnalysisReport,
} from "../types/release";

export default function Dashboard() {
  const [report, setReport] = useState<ReleaseAnalysisReport | null>(null);
  const [reports, setReports] = useState<ReleaseAnalysisReport[]>([]);
  const [loading, setLoading] = useState(false);
  const [historyLoading, setHistoryLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  async function loadReports() {
    try {
      setHistoryLoading(true);
      const result = await getReports();
      setReports(result);
    } catch {
      console.warn("Could not load report history.");
    } finally {
      setHistoryLoading(false);
    }
  }

  useEffect(() => {
    loadReports();
  }, []);

  async function handleAnalyze(request: AnalyzeReleaseRequest) {
    try {
      setLoading(true);
      setError(null);

      const result = await analyzeRelease(request);
      setReport(result);

      await loadReports();
    } catch {
      setError(
        "Could not connect to the backend. Please verify that the ASP.NET Core API is running on http://localhost:5086."
      );
    } finally {
      setLoading(false);
    }
  }

  return (
    <main className="min-h-screen overflow-hidden bg-slate-950 text-white">
      <div className="pointer-events-none fixed inset-0">
        <div className="absolute left-[-10%] top-[-10%] h-96 w-96 rounded-full bg-cyan-500/20 blur-3xl" />
        <div className="absolute right-[-10%] top-[20%] h-96 w-96 rounded-full bg-violet-500/20 blur-3xl" />
        <div className="absolute bottom-[-10%] left-[30%] h-96 w-96 rounded-full bg-blue-500/10 blur-3xl" />
      </div>

      <section className="relative mx-auto max-w-7xl px-6 py-10 lg:px-8">
        <motion.header
          initial={{ opacity: 0, y: 16 }}
          animate={{ opacity: 1, y: 0 }}
          transition={{ duration: 0.5 }}
          className="mb-10"
        >
          <div className="mb-5 inline-flex items-center gap-2 rounded-full border border-cyan-500/20 bg-cyan-500/10 px-4 py-2 text-sm font-semibold text-cyan-300">
            <Bot size={16} />
            Google Cloud Rapid Agent Hackathon
          </div>

          <div className="grid gap-8 lg:grid-cols-[1.2fr_0.8fr] lg:items-end">
            <div>
              <h1 className="max-w-4xl text-5xl font-black tracking-tight md:text-7xl">
                ReleaseGuard AI
              </h1>

              <p className="mt-5 max-w-3xl text-xl leading-8 text-slate-300">
                Agentic Release Safety Copilot powered by Gemini, Google Cloud Agent Builder, and GitLab MCP.
              </p>
            </div>

            <div className="rounded-3xl border border-cyan-500/20 bg-white/[0.04] p-6">
              <div className="flex items-center gap-3">
                <div className="rounded-2xl bg-cyan-400/10 p-3 text-cyan-300">
                  <ShieldCheck size={26} />
                </div>

                <div>
                  <p className="font-bold text-white">
                    Agent Workflow
                  </p>
                  <p className="text-sm text-slate-400">
                    Plan → Inspect → Reason → Recommend → Human Approval → Action
                  </p>
                </div>
              </div>
            </div>
          </div>
        </motion.header>

        <div className="grid gap-8">
          <ReleaseForm onAnalyze={handleAnalyze} loading={loading} />

          {error && (
            <div className="rounded-2xl border border-red-500/30 bg-red-500/10 p-4 text-red-200">
              {error}
            </div>
          )}

          {historyLoading && (
            <div className="rounded-2xl border border-slate-800 bg-white/[0.04] p-4 text-slate-400">
              Loading report history...
            </div>
          )}

          <ReportHistory
            reports={reports}
            selectedReportId={report?.id}
            onSelectReport={setReport}
          />

          {!report && !loading && (
            <section className="rounded-3xl border border-slate-800 bg-white/[0.04] p-8 text-center">
              <p className="text-lg font-semibold text-white">
                Ready for release analysis.
              </p>
              <p className="mt-2 text-slate-400">
                Click “Analyze Release” to generate the first agentic safety report.
              </p>
            </section>
          )}

          {report && (
            <motion.div
              initial={{ opacity: 0, y: 24 }}
              animate={{ opacity: 1, y: 0 }}
              transition={{ duration: 0.45 }}
              className="grid gap-8"
            >
              <div className="grid gap-8 lg:grid-cols-[0.8fr_1.2fr]">
                <RiskScoreCard report={report} />

                <section className="rounded-3xl border border-slate-800 bg-white/[0.04] p-6">
                  <p className="text-sm font-medium uppercase tracking-[0.3em] text-slate-500">
                    Executive Summary
                  </p>

                  <div className="mt-4 flex flex-wrap gap-2">
                    <span className="rounded-full border border-cyan-500/30 bg-cyan-500/10 px-3 py-1 text-xs font-semibold text-cyan-300">
                      Analysis: {report.analysisMode || "Unknown"}
                    </span>

                    <span className="rounded-full border border-violet-500/30 bg-violet-500/10 px-3 py-1 text-xs font-semibold text-violet-300">
                      Provider: {report.agentProvider || "Unknown"}
                    </span>

                    <span className="rounded-full border border-emerald-500/30 bg-emerald-500/10 px-3 py-1 text-xs font-semibold text-emerald-300">
                      Human-in-the-loop approval
                    </span>
                  </div>

                  <h2 className="mt-3 text-3xl font-bold text-white">
                    {report.projectName} — {report.releaseVersion}
                  </h2>

                  <p className="mt-4 text-lg leading-8 text-slate-300">
                    {report.executiveSummary}
                  </p>

                  <div className="mt-6 text-sm text-slate-500">
                    Report ID: {report.id}
                  </div>
                </section>
              </div>

              <AgentExecutionPanel report={report} />

              <AgentTimeline steps={report.agentSteps} />

              <RiskFactors risks={report.riskFactors} />

              <RecommendedActions actions={report.recommendedActions} />

              <GitLabIssuePreview report={report} />
            </motion.div>
          )}
        </div>
      </section>
    </main>
  );
}