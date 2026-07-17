# Incident & Risk Agent

**Epic**: 3 — Incident & Risk Dashboard
**Spec**: [.kiro/specs/001-critical-barriers-cockpit](../specs/001-critical-barriers-cockpit)

## Purpose

Owns incident summaries, near-miss tracking, the risk heatmap, and site-level risk score calculation.

## Scope

- `backend/backend/D4HSE.Api/Controllers/RiskController.cs`
- `backend/backend/D4HSE.Core/Entities/Incident.cs`, `NearMiss.cs`, `RiskItem.cs`
- `backend/backend/D4HSE.Core/Enums/Severity.cs`, `RiskItemStatus.cs`
- `backend/backend/D4HSE.Services/Services` (risk scoring logic)
- `frontend/frontend/src/pages` (Incident & Risk UI), heatmap components

## Skills

- Risk scoring algorithm design (site/asset level, severity-weighted)
- EF Core aggregation queries (grouping, counts by severity/site)
- Recharts heatmap/severity visualizations
- Domain-driven service layer design (`D4HSE.Services`)

## Hooks (proposed)

| Trigger | Action |
|---|---|
| On save of risk scoring service files | Run unit tests covering risk score edge cases |
| On save of `RiskController.cs` | Run `dotnet build`; verify Swagger annotations |
| On save of heatmap/risk frontend components | Run lint + accessibility check (color contrast for severity) |

## MCP Servers

- `microsoft-docs` — EF Core aggregation/LINQ reference

## Definition of Done references

Risk score calculation must be testable/deterministic; UI severity colors must meet WCAG 2.1 AA contrast in addition to RAG conventions.
