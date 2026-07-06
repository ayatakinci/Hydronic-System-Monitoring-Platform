"use client";

import { useEffect, useState } from "react";
import { fetchDashboardSummary } from "@/lib/api";
import type { DashboardSummary } from "@/lib/types";
import { DeviceCard } from "@/components/DeviceCard";
import { AlertsPanel } from "@/components/AlertsPanel";

const POLL_INTERVAL_MS = 5000;

export default function Home() {
  const [summary, setSummary] = useState<DashboardSummary | null>(null);
  const [error, setError] = useState<string | null>(null);
  const [lastUpdated, setLastUpdated] = useState<Date | null>(null);

  useEffect(() => {
    let cancelled = false;

    async function poll() {
      try {
        const data = await fetchDashboardSummary();
        if (!cancelled) {
          setSummary(data);
          setLastUpdated(new Date());
          setError(null);
        }
      } catch {
        if (!cancelled) setError("Could not reach the Gateway API.");
      }
    }

    poll();
    const interval = setInterval(poll, POLL_INTERVAL_MS);
    return () => {
      cancelled = true;
      clearInterval(interval);
    };
  }, []);

  const activeAlertDeviceIds = new Set(summary?.activeAlerts.map((a) => a.deviceId) ?? []);

  return (
    <div className="flex flex-1 flex-col bg-zinc-50 font-sans dark:bg-black">
      <main className="mx-auto flex w-full max-w-4xl flex-1 flex-col gap-8 px-6 py-12">
        <header className="flex flex-col gap-1">
          <h1 className="text-2xl font-semibold tracking-tight text-zinc-900 dark:text-zinc-50">
            Hydronic System Monitoring
          </h1>
          <p className="text-sm text-zinc-500 dark:text-zinc-400">
            {lastUpdated ? `Last updated ${lastUpdated.toLocaleTimeString()}` : "Connecting..."}
          </p>
        </header>

        {error && (
          <p className="rounded-lg border border-red-300 bg-red-50 px-4 py-3 text-sm text-red-700 dark:border-red-900 dark:bg-red-950/30 dark:text-red-300">
            {error}
          </p>
        )}

        <section className="flex flex-col gap-3">
          <h2 className="text-sm font-medium uppercase tracking-wide text-zinc-500 dark:text-zinc-400">
            Active Alerts
          </h2>
          <AlertsPanel alerts={summary?.activeAlerts ?? []} />
        </section>

        <section className="flex flex-col gap-3">
          <h2 className="text-sm font-medium uppercase tracking-wide text-zinc-500 dark:text-zinc-400">
            Zones
          </h2>
          <div className="grid grid-cols-1 gap-4 sm:grid-cols-2 lg:grid-cols-3">
            {(summary?.latestReadings ?? []).map((reading) => (
              <DeviceCard
                key={reading.deviceId}
                reading={reading}
                hasActiveAlert={activeAlertDeviceIds.has(reading.deviceId)}
              />
            ))}
          </div>
        </section>
      </main>
    </div>
  );
}
