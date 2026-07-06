import type { ReadingSummary } from "@/lib/types";

export function DeviceCard({
  reading,
  hasActiveAlert,
}: {
  reading: ReadingSummary;
  hasActiveAlert: boolean;
}) {
  return (
    <div
      className={`rounded-xl border p-5 shadow-sm ${
        hasActiveAlert
          ? "border-amber-400 bg-amber-50 dark:border-amber-700 dark:bg-amber-950/20"
          : "border-zinc-200 bg-white dark:border-zinc-800 dark:bg-zinc-900"
      }`}
    >
      <div className="flex items-center justify-between">
        <h3 className="text-sm font-medium text-zinc-500 dark:text-zinc-400">{reading.zone}</h3>
        <span className="text-xs text-zinc-400">{reading.deviceId}</span>
      </div>

      <div className="mt-3 flex items-baseline gap-4">
        <div>
          <span className="text-3xl font-semibold tabular-nums text-zinc-900 dark:text-zinc-50">
            {reading.temperatureCelsius.toFixed(1)}
          </span>
          <span className="ml-1 text-sm text-zinc-500">&deg;C</span>
        </div>
        <div>
          <span className="text-xl font-medium tabular-nums text-zinc-700 dark:text-zinc-300">
            {reading.flowRateLitersPerMinute.toFixed(1)}
          </span>
          <span className="ml-1 text-sm text-zinc-500">L/min</span>
        </div>
      </div>

      <p className="mt-3 text-xs text-zinc-400">
        Updated {new Date(reading.recordedAtUtc).toLocaleTimeString()}
      </p>
    </div>
  );
}
