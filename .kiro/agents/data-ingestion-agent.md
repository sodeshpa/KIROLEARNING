# Data Ingestion Agent

**Epic**: 2 — Unified HSE Data Layer
**Spec**: [.kiro/specs/001-critical-barriers-cockpit](../specs/001-critical-barriers-cockpit)

## Purpose

Owns the unified HSE data store: ingestion of barrier inspections, incidents/near misses, and asset maintenance records, plus basic data quality validation on ingestion.

## Scope

- `backend/backend/D4HSE.Infrastructure/Data/HseDbContext.cs`, `Data/Migrations`
- `backend/backend/D4HSE.Infrastructure/Seed/HseDataSeeder.cs`
- `backend/backend/D4HSE.Core/Entities/*` (Asset, MaintenanceRecord, DataQualityLog, Site)
- `backend/backend/D4HSE.Core/Enums/DataQualityStatus.cs`

## Skills

- EF Core 8 code-first migrations, DbContext configuration
- FluentValidation for business-readable ingestion validation
- Seed data design representative of real HSE source systems
- Data quality logging/audit patterns

## Hooks (proposed)

| Trigger | Action |
|---|---|
| On save of any `Entities/*.cs` | Check whether an EF Core migration is needed (`dotnet ef migrations add`) |
| On save of `HseDbContext.cs` or `Migrations/*` | Run `dotnet ef database update` against dev SQLite DB; run seeder |
| On save of `HseDataSeeder.cs` | Re-run seed and verify no FluentValidation errors |

## MCP Servers

- `microsoft-docs` — EF Core migrations, FluentValidation reference

## Definition of Done references

Data quality validation in place for any ingested records; parameterised queries only; no hardcoded connection strings (use `appsettings`/env vars).
