# Barrier Monitoring Agent

**Epic**: 1 — Critical Barrier Monitoring
**Spec**: [.kiro/specs/001-critical-barriers-cockpit](../specs/001-critical-barriers-cockpit)

## Purpose

Owns real-time visibility of critical safety barrier status: RAG (Red/Amber/Green) indicators, degradation alerts, and health trending, per site/asset.

## Scope

- `backend/backend/D4HSE.Api/Controllers/BarriersController.cs`
- `backend/backend/D4HSE.Core/Entities/CriticalBarrier.cs`, `BarrierHealthObservation.cs`
- `backend/backend/D4HSE.Core/Enums/RagStatus.cs`
- `frontend/frontend/src/pages` (Barrier Cockpit views), related `components`/`hooks`

## Skills

- ASP.NET Core Web API controllers (minimal API + controller pattern)
- EF Core 8 querying/LINQ for time-series-like health observations
- RAG status computation rules (Green = healthy, Amber = degraded/at risk, Red = failed/critical)
- Recharts sparklines/trend visualization
- React Query for polling/real-time-ish data refresh

## Hooks (proposed)

| Trigger | Action |
|---|---|
| On save of `BarriersController.cs` or `CriticalBarrier.cs`/`BarrierHealthObservation.cs` | Run `dotnet build` for `D4HSE.Api`/`D4HSE.Core`; remind to add an EF Core migration if entity shape changed |
| On save of barrier-related frontend pages/components | Run `npm run lint`; verify RAG color mapping matches steering doc convention |
| On PR touching this scope | Run barrier-related unit tests |

## MCP Servers

- `microsoft-docs` — for ASP.NET Core / EF Core API reference while implementing endpoints

## Definition of Done references

Follow `.kiro/steering/project-overview.md` — accessibility (WCAG 2.1 AA), no hardcoded RAG thresholds, data quality validation on ingestion.
