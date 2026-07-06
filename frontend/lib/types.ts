export interface ReadingSummary {
  id: string;
  deviceId: string;
  zone: string;
  temperatureCelsius: number;
  flowRateLitersPerMinute: number;
  recordedAtUtc: string;
}

export interface AlertSummary {
  id: string;
  deviceId: string;
  zone: string;
  type: string;
  severity: "Warning" | "Critical";
  triggeringValue: number;
  message: string;
  raisedAtUtc: string;
  resolvedAtUtc: string | null;
  isActive: boolean;
}

export interface DashboardSummary {
  latestReadings: ReadingSummary[];
  activeAlerts: AlertSummary[];
}
