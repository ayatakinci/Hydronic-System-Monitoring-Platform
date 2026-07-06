# AI-assisted development log

Running log of moments where Claude Code materially accelerated work on this project,
kept as genuine evidence for "ability to quickly adapt to new technologies using
AI-assisted development tools." Entries are added as milestones are completed, not
written in advance.

---

## 2026-07-06 — Project scaffold

- Used Claude Code to turn a hand-written architecture sketch (4 services, RabbitMQ,
  Postgres-per-service, YARP gateway) into a concrete build plan with explicit
  milestones, ports, and verification steps before any code was written.
- Environment had no local .NET SDK installed. Rather than stopping to install it,
  agreed with Claude on an approach of hand-writing `.csproj`/`Program.cs` files
  directly and verifying compilation through Docker multi-stage builds
  (`mcr.microsoft.com/dotnet/sdk:8.0`) instead of a local `dotnet build`.

## 2026-07-06 — Telemetry.Api (EF Core + MassTransit)

- Hand-wrote the DbContext, `Reading` entity, and a MassTransit `IConsumer<SensorReadingRecorded>`
  without ever having run `dotnet ef` locally. Generated the first real migration with
  `dotnet ef migrations add InitialCreate` inside a throwaway `dotnet/sdk:8.0` container
  attached to the compose network (no local SDK needed at all).
- Hit a real gotcha worth remembering: with no local SDK, Docker volume mounts from Git
  Bash on Windows get their `/src`-style paths silently mangled by MSYS path conversion
  (e.g. `-w /src/...` resolves to a bogus Windows path). Fix was `MSYS_NO_PATHCONV=1`
  prefixed on the `docker run` call.
- Also confirmed a subtlety about minimal-API `Program.cs` + `dotnet ef migrations add`:
  EF's design-time tooling actually executes the top-level statements up through
  `builder.Build()` (via `HostFactoryResolver`), so an unconditional
  `db.Database.Migrate()` call at startup runs during migration generation too — it only
  worked cleanly because the migration container was attached to the same Docker network
  as Postgres, so that no-op `Migrate()` call had something to connect to.

## 2026-07-06 — Alerting.Api (threshold rules + alert lifecycle)

- Deliberately isolated the threshold logic (`AlertRuleEvaluator`) as a static, pure
  function with no EF Core/MassTransit dependency, specifically so it could get real
  xUnit coverage without spinning up Postgres/RabbitMQ in tests. 13 tests, all passing,
  covering warning/critical boundaries and simultaneous multi-rule triggers.
- Went a step further than "insert a row per breach": the consumer tracks alert
  lifecycle (active/resolved) per device+type so a persistent condition across many
  simulated readings doesn't flood the alerts table — it resolves automatically once a
  later reading falls back in range. Worth calling out in the interview as a deliberate
  design choice, not default behavior.

## 2026-07-06 — Ingestion.Api (simulator + publisher)

- Split the simulator into two pure, dependency-free static helpers
  (`SensorDriftCalculator`, `SensorReadingMapper`) precisely so the "randomness +
  mean-reversion + clamping" math and the event-mapping/rounding logic could each get
  direct xUnit coverage, with the `Random`/MassTransit/timer bits left as thin glue in
  the `BackgroundService`. 8 tests, all passing, including a 1000-iteration bounds-check
  fuzz test over random deltas.
- Small correction from Claude mid-write: `new Random(seed: 42)` doesn't compile — the
  historical parameter name on that constructor overload is `Seed`, not `seed`; positional
  `new Random(42)` sidesteps the naming mismatch entirely.

## 2026-07-06 — Gateway.Api + full stack wiring

- Built the Gateway with YARP config-driven routing (`appsettings.json` Routes/Clusters),
  dispatching `/api/readings` to Telemetry or Ingestion purely by HTTP method (GET vs
  POST) since both services happen to use that same path for different purposes — a
  real routing decision, not just prefix-stripping.
- Real bug caught by actually running the composed stack rather than trusting the code
  by inspection: Telemetry's `/api/readings/latest` threw `InvalidOperationException`
  from EF Core — `GroupBy(...).Select(g => g.OrderByDescending(...).First())` translates
  fine standalone, but chaining a DTO-record projection + `.OrderBy()` directly after it
  does not translate on the Npgsql provider. Fix: materialize the one-row-per-device
  result with `ToListAsync()` first, then map to DTOs and order client-side (the result
  set is one row per device, so this is cheap). This is exactly the kind of EF Core
  translation gotcha that's easy to miss without actually exercising the endpoint.
- End-to-end verified for real: `docker compose up --build`, simulator publishes
  readings every 5s, a genuine `LowFlow` warning alert fired on `zone-b` when its
  simulated flow dipped below 5 L/min, then auto-resolved a few ticks later when flow
  recovered — visible live via `GET /api/dashboard/summary` on the Gateway.
- Also had to remap Postgres's host port from 5432 → 5433 in `docker-compose.yml`
  because another local project (`devtaskhub`) already had 5432 bound on the host —
  a reminder to always check `docker ps -a` for port conflicts before assuming a
  `docker compose up` failure is a code bug.

## 2026-07-06 — Next.js frontend

- `create-next-app` (Next.js 16.2.10) generated its own `AGENTS.md`/`CLAUDE.md` warning
  that this major version may differ from training data and pointing at
  `node_modules/next/dist/docs/`. Treated that as a legitimate framework signal (not
  something to ignore) and diff-checked the generated `page.tsx`/`layout.tsx` against
  known App Router conventions before writing the dashboard — no breaking changes
  affected this simple client-polling use case.
- Deliberate fix worth remembering: `NEXT_PUBLIC_*` env vars are inlined into the client
  bundle at *build* time, not read at container *runtime*. A `docker-compose.yml`
  `environment:` entry for `NEXT_PUBLIC_GATEWAY_URL` would silently do nothing once the
  image is built. Switched to a Dockerfile `ARG`/`ENV` pair plus `build.args` in compose,
  and verified the value actually landed by grepping the compiled bundle in
  `.next/static` for `localhost:8080`.
- Verified real browser-facing behavior, not just that the container started: confirmed
  `Access-Control-Allow-Origin: http://localhost:3000` is actually present on the
  Gateway's response (curl ignores CORS, so this needed an explicit `Origin` header to
  test meaningfully) and that the SSR'd page HTML contains the dashboard title.

## 2026-07-06 — Wrap-up

Built entirely without a local .NET SDK — every `dotnet build`/`dotnet ef`/`dotnet test`
in this log ran inside a throwaway `mcr.microsoft.com/dotnet/sdk:8.0` container, and the
services themselves ship as multi-stage Docker images. That constraint, plus Windows/Git
Bash's path-mangling quirks, ended up being the actual "new technology" ramp-up story for
this project — not just C#/EF Core/MassTransit syntax, but making an unfamiliar toolchain
work end-to-end without the usual local-install safety net, catching real bugs (the EF
Core `GroupBy` translation failure, the `NEXT_PUBLIC_*` build-time-vs-runtime mixup) by
actually running the composed stack rather than trusting the code by inspection.

## 2026-07-06 — Testing pass

- `dotnet test HydronicPlatform.sln` (via the throwaway SDK container) discovers and
  runs both `*.Tests` projects together: 21/21 passing (8 Ingestion, 13 Alerting).
- Playwright E2E suite in `e2e/` runs against the actual composed stack at
  `localhost:3000`, not a mock — one test asserts the dashboard reaches the Gateway and
  renders live zone data (`Boiler Room`, a `°C` reading) instead of the error banner;
  the other confirms the alerts section renders. Both passed on the first real run.
