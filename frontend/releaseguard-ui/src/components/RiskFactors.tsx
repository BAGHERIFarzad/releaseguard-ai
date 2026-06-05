import { AlertCircle } from "lucide-react";
import type { RiskFactor } from "../types/release";

interface RiskFactorsProps {
  risks: RiskFactor[];
}

function severityStyle(severity: string) {
  const value = severity.toLowerCase();

  if (value.includes("high")) {
    return "border-orange-500/30 bg-orange-500/10 text-orange-300";
  }

  if (value.includes("medium")) {
    return "border-yellow-500/30 bg-yellow-500/10 text-yellow-300";
  }

  return "border-cyan-500/30 bg-cyan-500/10 text-cyan-300";
}

export default function RiskFactors({ risks }: RiskFactorsProps) {
  return (
    <section className="rounded-3xl border border-slate-800 bg-white/[0.04] p-6">
      <div className="mb-6 flex items-center gap-3">
        <div className="rounded-2xl bg-orange-400/10 p-3 text-orange-300">
          <AlertCircle size={24} />
        </div>

        <div>
          <h2 className="text-2xl font-bold text-white">
            Detected Risk Factors
          </h2>
          <p className="text-sm text-slate-400">
            Evidence-based release risks detected by the agent.
          </p>
        </div>
      </div>

      <div className="grid gap-4 md:grid-cols-2">
        {risks.map((risk, index) => (
          <article
            key={`${risk.title}-${index}`}
            className="rounded-2xl border border-slate-800 bg-slate-950/70 p-5"
          >
            <div className="mb-3 flex items-center justify-between gap-3">
              <h3 className="font-bold text-white">
                {risk.title}
              </h3>

              <span className={`rounded-full border px-3 py-1 text-xs font-semibold ${severityStyle(risk.severity)}`}>
                {risk.severity}
              </span>
            </div>

            <p className="text-sm text-slate-400">
              <span className="font-semibold text-slate-300">Evidence: </span>
              {risk.evidence}
            </p>

            <p className="mt-3 text-sm text-slate-400">
              <span className="font-semibold text-slate-300">Recommendation: </span>
              {risk.recommendation}
            </p>
          </article>
        ))}
      </div>
    </section>
  );
}