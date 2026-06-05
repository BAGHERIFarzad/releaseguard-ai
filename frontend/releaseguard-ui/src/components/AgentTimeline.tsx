import { Bot, CheckCircle2 } from "lucide-react";
import type { AgentStep } from "../types/release";

interface AgentTimelineProps {
  steps: AgentStep[];
}

export default function AgentTimeline({ steps }: AgentTimelineProps) {
  return (
    <section className="rounded-3xl border border-slate-800 bg-white/[0.04] p-6">
      <div className="mb-6 flex items-center gap-3">
        <div className="rounded-2xl bg-violet-400/10 p-3 text-violet-300">
          <Bot size={24} />
        </div>

        <div>
          <h2 className="text-2xl font-bold text-white">
            Agent Timeline
          </h2>
          <p className="text-sm text-slate-400">
            Transparent multi-step reasoning and tool workflow.
          </p>
        </div>
      </div>

      <div className="space-y-4">
        {steps.map((step) => (
          <div
            key={step.order}
            className="rounded-2xl border border-slate-800 bg-slate-950/70 p-4"
          >
            <div className="flex items-start gap-4">
              <div className="mt-1 rounded-full bg-emerald-400/10 p-2 text-emerald-300">
                <CheckCircle2 size={18} />
              </div>

              <div>
                <p className="font-semibold text-white">
                  {step.order}. {step.name}
                </p>
                <p className="mt-1 text-sm text-slate-400">
                  {step.details}
                </p>
              </div>

              <span className="ml-auto rounded-full border border-emerald-500/20 bg-emerald-500/10 px-3 py-1 text-xs font-medium text-emerald-300">
                {step.status}
              </span>
            </div>
          </div>
        ))}
      </div>
    </section>
  );
}