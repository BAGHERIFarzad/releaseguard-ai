import { useState } from "react";
import { ShieldCheck, Loader2 } from "lucide-react";
import type { AnalyzeReleaseRequest } from "../types/release";

interface ReleaseFormProps {
  onAnalyze: (request: AnalyzeReleaseRequest) => Promise<void>;
  loading: boolean;
}

export default function ReleaseForm({ onAnalyze, loading }: ReleaseFormProps) {
  const [form, setForm] = useState<AnalyzeReleaseRequest>({
    projectName: "ReleaseGuard Demo API",
    repositoryUrl: "https://gitlab.com/demo/releaseguard-demo-api",
    releaseVersion: "v1.2.0",
    releaseGoal:
      "Analyze release v1.2.0. It includes authentication changes, payment webhook changes, one failing integration test, no rollback plan, and one open high-priority issue.",
    useDemoMode: true,
  });

  function updateField(field: keyof AnalyzeReleaseRequest, value: string | boolean) {
    setForm((current) => ({
      ...current,
      [field]: value,
    }));
  }

  async function handleSubmit(event: React.FormEvent<HTMLFormElement>) {
    event.preventDefault();
    await onAnalyze(form);
  }

  return (
    <form
      onSubmit={handleSubmit}
      className="rounded-3xl border border-cyan-500/20 bg-white/[0.04] p-6 shadow-2xl shadow-cyan-950/30"
    >
      <div className="mb-6 flex items-center gap-3">
        <div className="rounded-2xl bg-cyan-400/10 p-3 text-cyan-300">
          <ShieldCheck size={24} />
        </div>

        <div>
          <h2 className="text-2xl font-bold text-white">
            Analyze a Release
          </h2>
          <p className="text-sm text-slate-400">
            The agent will inspect release context and generate a safety report.
          </p>
        </div>
      </div>

      <div className="grid gap-4 md:grid-cols-2">
        <div>
          <label className="mb-2 block text-sm font-medium text-slate-300">
            Project name
          </label>
          <input
            value={form.projectName}
            onChange={(e) => updateField("projectName", e.target.value)}
            className="w-full rounded-2xl border border-slate-700 bg-slate-950/80 px-4 py-3 text-white outline-none transition focus:border-cyan-400"
            placeholder="ReleaseGuard Demo API"
          />
        </div>

        <div>
          <label className="mb-2 block text-sm font-medium text-slate-300">
            Release version
          </label>
          <input
            value={form.releaseVersion}
            onChange={(e) => updateField("releaseVersion", e.target.value)}
            className="w-full rounded-2xl border border-slate-700 bg-slate-950/80 px-4 py-3 text-white outline-none transition focus:border-cyan-400"
            placeholder="v1.2.0"
          />
        </div>
      </div>

      <div className="mt-4">
        <label className="mb-2 block text-sm font-medium text-slate-300">
          Repository URL
        </label>
        <input
          value={form.repositoryUrl}
          onChange={(e) => updateField("repositoryUrl", e.target.value)}
          className="w-full rounded-2xl border border-slate-700 bg-slate-950/80 px-4 py-3 text-white outline-none transition focus:border-cyan-400"
          placeholder="https://gitlab.com/demo/releaseguard-demo-api"
        />
      </div>

      <div className="mt-4">
        <label className="mb-2 block text-sm font-medium text-slate-300">
          Release goal
        </label>
        <textarea
          value={form.releaseGoal}
          onChange={(e) => updateField("releaseGoal", e.target.value)}
          rows={4}
          className="w-full resize-none rounded-2xl border border-slate-700 bg-slate-950/80 px-4 py-3 text-white outline-none transition focus:border-cyan-400"
          placeholder="Analyze this release and tell me if it is safe to deploy."
        />
      </div>

      <div className="mt-5 flex items-center justify-between gap-4">
        <label className="flex items-center gap-3 text-sm text-slate-300">
          <input
            type="checkbox"
            checked={form.useDemoMode}
            onChange={(e) => updateField("useDemoMode", e.target.checked)}
            className="h-4 w-4 accent-cyan-400"
          />

          <span>
            Use demo mode
            <span className="ml-2 text-xs text-slate-500">
              {form.useDemoMode
                ? "(mock report)"
                : "(Gemini live analysis)"}
            </span>
          </span>
        </label>

        <button
          type="submit"
          disabled={loading}
          className="inline-flex items-center gap-2 rounded-2xl bg-cyan-400 px-5 py-3 font-semibold text-slate-950 transition hover:bg-cyan-300 disabled:cursor-not-allowed disabled:opacity-60"
        >
          {loading ? (
            <>
              <Loader2 className="animate-spin" size={18} />
              Analyzing...
            </>
          ) : (
            <>
              <ShieldCheck size={18} />
              Analyze Release
            </>
          )}
        </button>
      </div>
    </form>
  );
}