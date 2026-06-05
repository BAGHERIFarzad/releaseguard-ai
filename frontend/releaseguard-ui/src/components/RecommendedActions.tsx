import { ClipboardCheck } from "lucide-react";
import type { RecommendedAction } from "../types/release";

interface RecommendedActionsProps {
  actions: RecommendedAction[];
}

export default function RecommendedActions({ actions }: RecommendedActionsProps) {
  return (
    <section className="rounded-3xl border border-slate-800 bg-white/[0.04] p-6">
      <div className="mb-6 flex items-center gap-3">
        <div className="rounded-2xl bg-cyan-400/10 p-3 text-cyan-300">
          <ClipboardCheck size={24} />
        </div>

        <div>
          <h2 className="text-2xl font-bold text-white">
            Recommended Actions
          </h2>
          <p className="text-sm text-slate-400">
            Action plan prepared by the agent.
          </p>
        </div>
      </div>

      <div className="space-y-4">
        {actions.map((action, index) => (
          <div
            key={`${action.title}-${index}`}
            className="flex flex-col gap-3 rounded-2xl border border-slate-800 bg-slate-950/70 p-5 md:flex-row md:items-center md:justify-between"
          >
            <div>
              <p className="font-bold text-white">
                {index + 1}. {action.title}
              </p>

              <p className="mt-1 text-sm text-slate-400">
                Suggested owner: {action.ownerSuggestion}
              </p>
            </div>

            <div className="flex items-center gap-2">
              <span className="rounded-full border border-orange-500/30 bg-orange-500/10 px-3 py-1 text-xs font-semibold text-orange-300">
                {action.priority}
              </span>

              {action.requiresHumanApproval && (
                <span className="rounded-full border border-cyan-500/30 bg-cyan-500/10 px-3 py-1 text-xs font-semibold text-cyan-300">
                  Human approval
                </span>
              )}
            </div>
          </div>
        ))}
      </div>
    </section>
  );
}