import type { DashboardSummary } from "./types";

const GATEWAY_URL = process.env.NEXT_PUBLIC_GATEWAY_URL ?? "http://localhost:8080";

export async function fetchDashboardSummary(): Promise<DashboardSummary> {
  const res = await fetch(`${GATEWAY_URL}/api/dashboard/summary`, { cache: "no-store" });

  if (!res.ok) {
    throw new Error(`Gateway returned ${res.status}`);
  }

  return res.json();
}
