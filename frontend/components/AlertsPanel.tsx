import type { AlertSummary } from "@/lib/types";

function severityClasses(severity: string) {
  return severity === "Critical"
    ? "border-red-300 bg-red-50 text-red-800 dark:border-red-900 dark:bg-red-950/30 dark:text-red-300"
    : "border-amber-300 bg-amber-50 text-amber-800 dark:border-amber-900 dark:bg-amber-950/30 dark:text-amber-300";
}

export function AlertsPanel({ alerts }: { alerts: AlertSummary[] }) {
  if (alerts.length === 0) {
    return (
      <p className="rounded-lg border border-zinc-200 bg-white px-4 py-3 text-sm text-zinc-500 dark:border-zinc-800 dark:bg-zinc-900 dark:text-zinc-400">
        No active alerts. All zones within normal range.
      </p>
    );
  }

  return (
    <ul className="flex flex-col gap-2">
      {alerts.map((alert) => (
        <li
          key={alert.id}
          className={`rounded-lg border px-4 py-3 text-sm ${severityClasses(alert.severity)}`}
        >
          <div className="flex items-center justify-between font-medium">
            <span>
              {alert.zone} &mdash; {alert.type}
            </span>
            <span className="text-xs uppercase tracking-wide">{alert.severity}</span>
          </div>
          <p className="mt-1">{alert.message}</p>
        </li>
      ))}
    </ul>
  );
}
