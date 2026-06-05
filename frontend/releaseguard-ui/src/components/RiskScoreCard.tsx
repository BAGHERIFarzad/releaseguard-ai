import { AlertTriangle, CheckCircle2, ShieldAlert } from "lucide-react";
import type { ReleaseAnalysisReport } from "../types/release";

interface RiskScoreCardProps {
  report: ReleaseAnalysisReport;
}

function getRiskStyle(level: string) {
  const normalized = level.toLowerCase();

  if (normalized.includes("critical")) {
    return {
      label: "Critical Risk",
      icon: ShieldAlert,
      color: "text-red-300",
      border: "border-red-500/30",
      bg: "bg-red-500/10",
    };
  }

  if (normalized.includes("high")) {
    return {
      label: "High Risk",
      icon: AlertTriangle,
      color: "text-orange-300",
      border: "border-orange-500/30",
      bg: "bg-orange-500/10",
    };
  }

  return {
    label: "Controlled Risk",
    icon: CheckCircle2,
    color: "text-emerald-300",
    border: "border-emerald-500/30",
    bg: "bg-emerald-500/10",
  };
}

export default function RiskScoreCard({ report }: RiskScoreCardProps) {
  const style = getRiskStyle(report.riskLevel);
  const Icon = style.icon;

  return (
    <section className={`rounded-3xl border ${style.border} ${style.bg} p-6`}>
      <div className="flex items-center justify-between">
        <div>
          <p className="text-sm font-medium uppercase tracking-[0.3em] text-slate-400">
            Risk Score
          </p>

          <div className="mt-3 flex items-end gap-2">
            <span className="text-6xl font-black text-white">
              {report.riskScore}
            </span>
            <span className="mb-2 text-2xl text-slate-400">/100</span>
          </div>

          <p className={`mt-3 text-lg font-bold ${style.color}`}>
            {style.label}
          </p>
        </div>

        <div className={`rounded-3xl border ${style.border} bg-slate-950/60 p-5 ${style.color}`}>
          <Icon size={42} />
        </div>
      </div>

      <div className="mt-6 h-3 overflow-hidden rounded-full bg-slate-900">
        <div
          className="h-full rounded-full bg-gradient-to-r from-cyan-400 via-blue-500 to-violet-500"
          style={{ width: `${Math.min(report.riskScore, 100)}%` }}
        />
      </div>
    </section>
  );
}