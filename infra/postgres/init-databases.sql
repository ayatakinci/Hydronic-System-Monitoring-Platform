-- Creates one logical database per service. Each service's connection string points
-- only at its own database — this is what makes "database-per-service" real even
-- though all databases live in a single Postgres container for this demo.
CREATE DATABASE telemetry_db;
CREATE DATABASE alerting_db;
