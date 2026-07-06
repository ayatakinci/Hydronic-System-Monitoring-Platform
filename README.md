# Hydronic System Monitoring Platform

A microservices-based monitoring platform for hydronic (water-based heating/cooling)
systems: simulated sensors publish readings onto a message bus, an independent telemetry
service stores history, an independent alerting service raises and resolves threshold
alerts, a gateway composes both for the frontend, and a Next.js dashboard shows it all
live.

Built as a focused portfolio project to demonstrate a real microservices split — not a
monolith split into folders — for an Application Software Developer role that emphasizes
modern web/C# stacks, full-lifecycle ownership across architecture/design/QA, and an
AI-first development workflow.

## Why this project, and what it's meant to demonstrate

| Requirement from the role | Where it shows up here |
|---|---|
| Modern tech (React, C#) | Next.js/TypeScript frontend + 4 ASP.NET Core (.NET 8) services |
| Architecture & design patterns | Real service boundaries, database-per-service, pub/sub decoupling, BFF composition (see below) |
| End-to-end ownership (UX → architecture → implementation → validation) | One person designed, built, containerized, and tested all 4 services + frontend |
| "Everyone a tester" quality mindset | xUnit unit tests co-located with the logic they cover, plus a Playwright E2E test against the real composed stack |
| AI-assisted development | [docs/ai-log.md](docs/ai-log.md) — a genuine, dated log of where Claude Code accelerated ramp-up on unfamiliar .NET tooling, including the mistakes and fixes along the way |
| Integration with backend systems/devices | RabbitMQ pub/sub between services; a simulated device-ingestion endpoint standing in for real hardware |

## Architecture decisions worth discussing in an interview

- **Ingestion never calls Telemetry or Alerting directly.** It only publishes
  `SensorReadingRecorded` to RabbitMQ. Telemetry and Alerting each consume it
  independently. Ingestion has zero knowledge of who's listening — the textbook
  definition of decoupling, not just "many small APIs talking to each other over HTTP."
- **Database-per-service is real, not cosmetic.** Telemetry and Alerting each have their
  own logical Postgres database (`telemetry_db`, `alerting_db`) with their own
  connection string. Neither service can join across the other's tables even though
  both databases happen to live in one Postgres container for this demo.
- **The Gateway is a BFF, not just a reverse proxy.** Most of its routes are YARP
  passthroughs (dispatched by HTTP method, since Ingestion's `POST /api/readings` and
  Telemetry's `GET /api/readings` share a path), but `GET /api/dashboard/summary` is the
  Gateway's own logic: it fans out to Telemetry and Alerting in parallel and merges the
  result, so the frontend never needs to know two separate services exist.
- **Alerts have a lifecycle, not just an insert-per-breach.** Alerting tracks
  active/resolved state per device+rule type, so a threshold breach that persists across
  many simulated readings doesn't flood the alerts table, and conditions auto-resolve
  once a later reading falls back in range.

## Running it

```
docker compose up --build
```

- Dashboard: http://localhost:3000
- Gateway API: http://localhost:8080
- RabbitMQ management UI: http://localhost:15672 (guest/guest)

Full architecture diagram, port map, and how to add an EF Core migration:
see [CLAUDE.md](CLAUDE.md).

## Testing

- `src/Services/*/**.Tests` — xUnit unit tests for the pure logic in each service
  (threshold rule evaluation in Alerting, simulator drift math + event mapping in
  Ingestion) — no infrastructure required to run them.
- `e2e/` — a Playwright smoke test against the fully composed Docker stack, confirming
  the dashboard actually reaches the Gateway and renders live data.

Commands for both are in [CLAUDE.md](CLAUDE.md#testing).
