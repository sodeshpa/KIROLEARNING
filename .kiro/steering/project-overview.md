# D4HSE Digital Cockpit — Project Overview

## Purpose

The Digital HSE Cockpit (D4HSE) is an MVP product built for HSE (Health, Safety & Environment) managers. It provides a single-pane-of-glass view of barrier health, incidents, risks, and AI-assisted insights to support operational decision-making.

## MVP Delivery Window

8–12 weeks.

## Target Users

- HSE Managers (primary)
- Site/Asset Operations Teams
- Executive Leadership (secondary, via Executive Cockpit)

## Core Value Proposition

- Real-time critical barrier status visibility
- Unified HSE data from multiple source systems
- Operational risk awareness through incident and near-miss tracking
- AI Copilot for natural language querying of HSE data
- Executive KPI dashboard for management oversight

---

## MVP Epics

### Epic 1: Critical Barrier Monitoring

Business outcome: Real-time visibility of safety barrier status.

Key features:
- Display top critical barriers by site or asset
- Green / Amber / Red (RAG) status indicators
- Barrier degradation alerts
- Trending of barrier health over time

### Epic 2: Unified HSE Data Layer

Business outcome: Single source of truth for HSE data.

Key features:
- Ingest 2–3 priority data sources:
  - Barrier inspections
  - Incidents and near misses
  - Asset maintenance records
- Basic data quality validation on ingestion

### Epic 3: Incident & Risk Dashboard

Business outcome: Faster operational risk awareness.

Key features:
- Incident summary view
- Near-miss tracking
- Risk heatmap (site/asset level)
- Site-level risk score calculation

### Epic 4: AI Copilot for HSE

Business outcome: Quick access to actionable insights via natural language.

Key features:
- Natural language query interface, e.g.:
  - "Show barriers at risk in Refinery X"
  - "What incidents occurred this month?"
- Retrieval-augmented generation (RAG) over ingested HSE data
- Recommended actions based on predefined rules

### Epic 5: Executive Cockpit

Business outcome: Management visibility into HSE performance.

Key features:
- KPI dashboard
- Open critical risks summary
- Barrier health score
- Compliance status summary

---

## Architecture Principles

- Prefer modular, loosely coupled components so each epic can be developed and deployed independently.
- Data ingestion (Epic 2) is a shared foundation — prioritise it early so Epics 1, 3, and 4 have real data to work with.
- Use event-driven patterns for barrier alerts and degradation notifications.
- AI Copilot (Epic 4) should be built on a RAG pattern; do not hardcode query responses.
- All dashboards must be accessible (WCAG 2.1 AA minimum).
- RAG status colours must follow: Green = healthy, Amber = degraded/at risk, Red = failed/critical.

## Data Concepts

| Entity | Description |
|---|---|
| Barrier | A safety control or safeguard protecting against a hazard |
| Barrier Inspection | A record of a scheduled or ad-hoc check on a barrier |
| Incident | A safety event that has occurred (injury, spill, fire, etc.) |
| Near Miss | An unplanned event that did not result in harm but had the potential to |
| Asset | A physical installation or piece of equipment associated with barriers |
| Site | A geographic or operational location grouping assets |
| Risk Score | A calculated measure of site-level risk based on incidents and barrier health |

## Definition of Done (per feature)

- Functionality meets acceptance criteria defined in the relevant epic
- Unit and integration tests written and passing
- Accessible UI (keyboard navigable, screen-reader compatible, sufficient colour contrast)
- Data quality validation in place for any ingested records
- No hardcoded credentials or environment-specific values in code
- Feature flagged if not ready for production release

## Coding Standards

- Use parameterised queries and input validation for all data access.
- Never commit secrets, API keys, or connection strings — use environment variables or a secrets manager.
- Follow the project's established language/framework conventions; do not introduce new dependencies without team agreement.
- Write meaningful commit messages referencing the relevant Epic/Story ID.
- Keep PRs focused — one concern per pull request where possible.
