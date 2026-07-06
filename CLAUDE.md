# Hydronic System Monitoring Platform

Portfolio project: a microservices-based monitoring platform for hydronic (water-based
heating/cooling) systems, simulating sensor ingestion, historical telemetry storage, and
threshold-based alerting. Built as interview prep for an Application Software Developer
role emphasizing modern web/C# stacks, full-lifecycle ownership, and AI-assisted development.

## Architecture

```
                      ┌──────────────┐
 virtual sensors ───► │ Ingestion.Api│ ── publishes SensorReadingRecorded ──► RabbitMQ
 (simulator +         └──────────────┘                                         │  │
  POST /api/readings)                                                          │  │
                                                                                ▼  ▼
                                                              ┌──────────────────┐ ┌──────────────┐
                                                              │  Telemetry.Api   │ │ Alerting.Api │
                                                              │  (telemetry_db)  │ │ (alerting_db)│
                                                              └──────────────────┘ └──────────────┘
                                                                        ▲                ▲
                                                                        │  HTTP          │  HTTP
                                                                        └───────┬────────┘
                                                                          ┌────────────┐
                                                                          │ Gateway.Api│ (YARP + composed BFF endpoint)
                                                                          └────────────┘
                                                                                ▲
                                                                                │ HTTP (polling)
                                                                          ┌────────────┐
                                                                          │  frontend  │ (Next.js)
                                                                          └────────────┘
```

- **Ingestion.Api** — producer only. Has no knowledge of consumers. Generates simulated
  readings on a timer (`SensorSimulatorService`) and accepts manual `POST /api/readings`.
  Publishes `SensorReadingRecorded` via MassTransit/RabbitMQ.
- **Telemetry.Api** — consumes `SensorReadingRecorded`, persists to its own `telemetry_db`
  (EF Core/Npgsql), exposes `GET /api/readings` (historical) and `GET /api/readings/latest`.
- **Alerting.Api** — consumes `SensorReadingRecorded`, runs threshold rules, persists alerts
  to its own `alerting_db`, exposes `GET /api/alerts`.
- **Gateway.Api** — YARP reverse proxy for passthrough routes, plus a composed
  `GET /api/dashboard/summary` that fans out to Telemetry + Alerting and merges results —
  the actual reason a gateway exists, not just routing.
- **frontend** — Next.js dashboard polling the Gateway.

Why database-per-service even though it's one Postgres container: each service's
connection string only ever points at its own logical database (`telemetry_db` /
`alerting_db`), created via an init script. No service can join across the other's tables —
the isolation is real, even if the infra is a single container for a demo.

## Running everything

```
docker compose up --build
```

- Frontend: http://localhost:3000
- Gateway: http://localhost:8080
- RabbitMQ management UI: http://localhost:15672 (guest/guest)

## Ports

| Service    | Container port | Host port |
|------------|-----------------|-----------|
| Postgres   | 5432            | 5433      |
| RabbitMQ   | 5672 / 15672    | 5672 / 15672 |
| Ingestion  | 8080            | 5081      |
| Telemetry  | 8080            | 5082      |
| Alerting   | 8080            | 5083      |
| Gateway    | 8080            | 8080      |
| Frontend   | 3000            | 3000      |

## Adding an EF Core migration

There's no local .NET SDK in this environment, so migrations are generated inside a
throwaway SDK container attached to the compose network (`docker compose up -d postgres
rabbitmq` first). On Windows/Git Bash, `MSYS_NO_PATHCONV=1` is required or the `/src`-style
paths get mangled. Example for Telemetry.Api:

```
MSYS_NO_PATHCONV=1 docker run --rm \
  --network hydronicsystemmonitoringplatform_default \
  -e ConnectionStrings__TelemetryDb="Host=postgres;Port=5432;Database=telemetry_db;Username=hydronic;Password=hydronic_dev_password" \
  -e RabbitMq__Host=rabbitmq \
  -v "$(pwd):/src" \
  -w /src/src/Services/Telemetry/Telemetry.Api \
  mcr.microsoft.com/dotnet/sdk:8.0 \
  bash -c "dotnet tool install --global dotnet-ef --version 8.0.10 >/tmp/ef.log 2>&1; export PATH=\"\$PATH:/root/.dotnet/tools\"; dotnet ef migrations add <Name> -o Data/Migrations"
```

Swap `TelemetryDb`/`telemetry_db`/the working directory for `AlertingDb`/`alerting_db`/
`Alerting.Api` to migrate that service instead. (See `docs/ai-log.md` for why the
compose-network attachment and the env var overrides are both necessary.)

## Testing

- xUnit unit tests per service (`Ingestion.Api.Tests`, `Alerting.Api.Tests`) — run the
  whole solution's tests with:
  ```
  docker run --rm -v "$(pwd):/src" -w /src/src mcr.microsoft.com/dotnet/sdk:8.0 dotnet test HydronicPlatform.sln
  ```
- Playwright E2E smoke test in `e2e/` against the fully composed stack (run
  `docker compose up --build -d` first, then from `e2e/`: `npm install`, `npx playwright
  install chromium`, `npx playwright test`).

## AI-assisted development log

See [docs/ai-log.md](docs/ai-log.md) for a running log of where Claude Code accelerated
ramp-up on unfamiliar tooling (EF Core migrations, MassTransit, YARP) — kept as genuine
evidence of the AI-first workflow this role expects.
