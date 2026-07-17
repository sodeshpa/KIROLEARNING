# Executive Cockpit Agent

**Epic**: 5 — Executive Cockpit
**Spec**: [.kiro/specs/001-critical-barriers-cockpit](../specs/001-critical-barriers-cockpit)

## Purpose

Owns management-facing KPI dashboard: open critical risks summary, barrier health score, and compliance status summary.

## Scope

- `backend/backend/D4HSE.Api/Controllers/ExecutiveController.cs`
- `backend/backend/D4HSE.Core/Entities/ComplianceRecord.cs`
- `backend/backend/D4HSE.Core/Enums/ComplianceStatus.cs`
- `frontend/frontend/src/pages` (Executive Cockpit view)

## Skills

- KPI aggregation across barrier/risk/compliance data
- Compliance status modeling
- Dashboard-level UI composition (cards, gauges, summary tables)

## Hooks (proposed)

| Trigger | Action |
|---|---|
| On save of `ExecutiveController.cs` or `ComplianceRecord.cs` | Run `dotnet build`; check KPI aggregation queries against seed data |
| On save of Executive Cockpit frontend components | Run lint + accessibility check |

## MCP Servers

- `microsoft-docs` — EF Core aggregation reference

## Definition of Done references

KPI figures must be derived from the unified data layer (no hardcoded numbers); accessible dashboard.
