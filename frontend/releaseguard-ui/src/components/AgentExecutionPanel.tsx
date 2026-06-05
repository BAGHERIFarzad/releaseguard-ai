import {
  Bot,
  CheckCircle2,
  GitBranch,
  ShieldCheck,
  Sparkles,
} from "lucide-react";
import type { ReleaseAnalysisReport } from "../types/release";

interface AgentExecutionPanelProps {
  report: ReleaseAnalysisReport;
}

function isGemini(report: ReleaseAnalysisReport) {
  return report.analysisMode?.toLowerCase().includes("gemini");
}

export default function AgentExecutionPanel({
  report,
}: AgentExecutionPanelProps) {
  const geminiMode = isGemini(report);

  const items = [
    {
      label: "Analysis engine",
      value: geminiMode ? "Gemini live analysis" : "Demo mock analysis",
      icon: geminiMode ? Sparkles : Bot,
      color: geminiMode
        ? "border-violet-500/30 bg-violet-500/10 text-violet-300"
        : "border-cyan-500/30 bg-cyan-500/10 text-cyan-300",
    },
    {
      label: "Agent provider",
      value: report.agentProvider || "Unknown provider",
      icon: Bot,
      color: "border-cyan-500/30 bg-cyan-500/10 text-cyan-300",
    },
    {
      label: "Human control",
      value: "Approval required before GitLab action",
      icon: ShieldCheck,
      color: "border-emerald-500/30 bg-emerald-500/10 text-emerald-300",
    },
    {
      label: "Action layer",
      value: "GitLab API issue creation",
      icon: GitBranch,
      color: "border-orange-500/30 bg-orange-500/10 text-orange-300",
    },
  ];

  return (
    <section className="rounded-3xl border border-cyan-500/20 bg-gradient-to-br from-cyan-500/10 via-slate-950/80 to-violet-500/10 p-6 shadow-2xl shadow-cyan-950/20">
      <div className="mb-6 flex items-center gap-3">
        <div className="rounded-2xl bg-cyan-400/10 p-3 text-cyan-300">
          <Sparkles size={24} />
        </div>

        <div>
          <h2 className="text-2xl font-bold text-white">
            Agent Execution Mode
          </h2>
          <p className="text-sm text-slate-400">
            Transparent view of how this report was generated and how actions are executed.
          </p>
        </div>
      </div>

      <div className="grid gap-4 md:grid-cols-2 xl:grid-cols-4">
        {items.map((item) => {
          const Icon = item.icon;

          return (
            <article
              key={item.label}
              className="rounded-2xl border border-slate-800 bg-slate-950/70 p-5"
            >
              <div
                className={`mb-4 inline-flex rounded-2xl border p-3 ${item.color}`}
              >
                <Icon size={22} />
              </div>

              <p className="text-xs font-semibold uppercase tracking-[0.25em] text-slate-500">
                {item.label}
              </p>

              <p className="mt-2 text-sm font-semibold leading-6 text-white">
                {item.value}
              </p>
            </article>
          );
        })}
      </div>

      <div className="mt-5 rounded-2xl border border-slate-800 bg-slate-950/70 p-4">
        <div className="flex items-start gap-3">
          <CheckCircle2 className="mt-1 text-emerald-300" size={20} />

          <div>
            <p className="font-semibold text-white">
              Current execution path
            </p>

            <p className="mt-1 text-sm leading-6 text-slate-400">
              User request → {geminiMode ? "Gemini reasoning" : "Demo report"} → structured risk report → human approval → GitLab issue creation.
            </p>
          </div>
        </div>
      </div>
    </section>
  );
}