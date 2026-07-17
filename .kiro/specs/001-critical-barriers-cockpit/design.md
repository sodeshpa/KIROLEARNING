# Design: Critical Barriers Cockpit

**Feature Branch**: `001-critical-barriers-cockpit`
**Status**: Draft
**Last Updated**: 2026-07-12

---

## 1. Architecture Overview

The D4HSE MVP follows a layered architecture with clear separation between data ingestion, domain logic, API, and presentation layers. All components are web/desktop accessible; no native mobile client is in scope.

```
┌─────────────────────────────────────────────────────────────┐
│                        Presentation Layer                    │
│  ┌──────────────┐  ┌──────────────┐  ┌───────────────────┐  │
│  │  Barrier     │  │  Incident &  │  │  Executive        │  │
│  │  Cockpit UI  │  │  Risk UI     │  │  Cockpit UI       │  │
│  └──────────────┘  └──────────────┘  └───────────────────┘  │
│  ┌─────────────────────────────────────────────────────────┐ │
│  │               AI Copilot Chat UI                        │ │
│  └─────────────────────────────────────────────────────────┘ │
└─────────────────────────────┬───────────────────────────────┘
                              │ REST / GraphQL
┌─────────────────────────────▼───────────────────────────────┐
│                          API Layer                           │
│  ┌──────────────┐  ┌──────────────┐  ┌───────────────────┐  │
│  │  Barrier API │  │  Risk API    │  │  Executive API    │  │
│  └──────────────┘  └──────────────┘  └───────────────────┘  │
│  ┌─────────────────────────────────────────────────────────┐ │
│  │               AI Copilot API                            │ │
│  └─────────────────────────────────────────────────────────┘ │
└─────────────────────────────┬───────────────────────────────┘
                              │
┌─────────────────────────────▼───────────────────────────────┐
│                        Domain / Service Layer                │
│  ┌──────────────┐  ┌──────────────┐  ┌───────────────────┐  │
│  │  Barrier     │  │  Risk Score  │  │  Compliance       │  │
│  │  Service     │  │  Service     │  │  Service          │  │
│  └──────────────┘  └──────────────┘  └───────────────────┘  │
│  ┌──────────────┐  ┌─────────────────────────────────────┐  │
│  │  Incident    │  │   RAG / Recommendation Engine       │  │
│  │  Service     │  │   (AI Copilot)                      │  │
│  └──────────────┘  └─────────────────────────────────────┘  │
└─────────────────────────────┬───────────────────────────────┘
                              │
┌─────────────────────────────▼───────────────────────────────┐
│                      Data Layer                              │
│  ┌──────────────────────────────────────────────────────┐   │
│  │  HSE Unified Data Store  (relational + vector index) │   │
│  └──────────────────────────────────────────────────────┘   │
│  ┌──────────────┐  ┌──────────────┐  ┌───────────────────┐  │
│  │  Ingestion   │  │  Data        │  │  Audit / Quality  │  │
│  │  Pipeline    │  │  Validator   │  │  Log              │  │
│  └──────────────┘  └──────────────┘  └───────────────────┘  │
└─────────────────────────────┬───────────────────────────────┘
                              │ Batch / Scheduled Import
┌─────────────────────────────▼───────────────────────────────┐
│                    Source Systems                            │
│  ┌──────────────┐  ┌──────────────┐  ┌───────────────────┐  │
│  │  Barrier     │  │  Incident /  │  │  Asset            │  │
│  │  Inspections │  │  Near Miss   │  │  Maintenance      │  │
│  └──────────────┘  └──────────────┘  └───────────────────┘  │
└─────────────────────────────────────────────────────────────┘
```

---

## 1b. Technology Stack

| Layer | Technology | Notes |
|---|---|---|
| **Frontend** | React 18 + Vite | Fast dev server, ES modules, JSX |
| **UI Components** | Tailwind CSS + shadcn/ui | Utility-first styling, accessible component primitives |
| **Charts** | Recharts | Composable charts for trend sparklines, heatmap, gauges |
| **State / Data Fetching** | React Query (TanStack Query) | Server-state caching, loading/error states |
| **Routing** | React Router v6 | Client-side navigation between cockpit views |
| **HTTP Client** | Axios | Typed API service layer |
| **Backend** | .NET 8 Web API | RESTful API, minimal API + controller pattern |
| **ORM** | Entity Framework Core 8 | Code-first migrations, LINQ queries |
| **Database** | SQLite (dev) / SQL Server (prod) | Swap via connection string; EF Core abstracts the difference |
| **Validation** | FluentValidation | Business-readable validation messages for data quality |
| **API Docs** | Swagger / Swashbuckle | Auto-generated OpenAPI spec |
| **CORS** | .NET CORS middleware | Configured for React dev server (localhost:5173) |

### Folder Structure

```
DigitalHSECockpit/
├── backend/
│   ├── D4HSE.sln
│   ├── D4HSE.Api/               # .NET 8 Web API
│   │   ├── Controllers/
│   │   ├── Models/              # DTOs / response models
│   │   └── Program.cs
│   ├── D4HSE.Core/              # Domain models, interfaces
│   │   ├── Entities/
│   │   └── Interfaces/
│   ├── D4HSE.Infrastructure/    # EF Core, repositories, seed data
│   │   ├── Data/
│   │   ├── Repositories/
│   │   └── Seed/
│   └── D4HSE.Services/          # Business logic, risk scoring
│       └── Services/
└── frontend/
    ├── src/
    │   ├── api/                 # Axios service layer
    │   ├── components/          # Shared UI components
    │   ├── pages/               # Route-level page components
    │   ├── hooks/               # Custom React Query hooks
    │   └── main.jsx
    ├── index.html
    ├── vite.config.js
    └── package.json
```

---

## 2. Component Design

### 2.1 Unified HSE Data Layer (Epic 2 — foundation)

**Ingestion Pipeline**
- Scheduled batch job (configurable interval; no streaming in MVP)
- Accepts three source categories: barrier inspections, incidents/near misses, asset maintenance records
- Normalises source records into the canonical HSE data model
- Passes each record through the Data Validator before persisting

**Data Validator**
- Checks required fields per record type (see field tables below)
- Validates site/asset references exist in the reference data store
- Checks date consistency (observation date ≤ today, no future-dated records)
- Checks status values against allowed enumerations
- On failure: writes a quality issue record to the Audit/Quality Log; does not persist the raw record to the main store
- Returns a business-readable quality message for each failed check

**HSE Unified Data Store**
- Relational tables for structured querying (barriers, incidents, near misses, maintenance, risk items, compliance)
- Vector index (embeddings) over ingested text fields to support RAG queries in the AI Copilot
- All records carry `source_category`, `site_id`, `asset_id`, `ingested_at`, and `data_quality_status` columns

**Audit / Quality Log**
- Stores every validation failure with: record identifier, field name, issue description, ingestion timestamp
- Surfaced in the UI as data quality indicators on affected metrics

---

### 2.2 Critical Barriers Cockpit (Epic 1)

**Barrier Service**
- `getBarriersByContext(siteId?, assetId?)` — returns ranked barrier list with current RAG status
- `getBarrierTrend(barrierId, periodDays)` — returns time-series health observations
- `getDegradedBarriers(siteId?)` — returns barriers where latest status is worse than previous observation
- RAG status derivation: threshold values (Green/Amber/Red cutoffs) are configuration-driven, set by HSE stakeholders prior to implementation

**Barrier Cockpit UI**
- Filter bar: site selector, asset selector (cascading)
- Barrier list: sorted by criticality (descending), shows name, site/asset, RAG badge, trend arrow (↑ ↓ →), last assessed date
- Degraded barriers row: highlighted with Amber/Red background + degradation flag icon
- Trend sparkline per barrier (last N observations)
- Data quality indicator: banner shown when one or more contributing records have quality issues
- Empty states: "No barriers found for this selection" vs "Data unavailable for this period" — distinct messages

**RAG Status Rules**
- Green: barrier condition meets or exceeds threshold; no open degradation flags
- Amber: barrier condition below threshold OR one open degradation flag within assessment window
- Red: barrier condition critically below threshold OR multiple open degradation flags OR overdue inspection
- Status conflicts across records: conservative rule applied (highest severity status wins); conflict flagged in UI

---

### 2.3 Incident & Risk Dashboard (Epic 3)

**Incident Service**
- `getIncidentSummary(siteId?, assetId?, fromDate, toDate)` — counts by severity, type
- `getNearMissSummary(siteId?, assetId?, fromDate, toDate)` — counts, patterns
- `getRiskHeatmap(period)` — returns site-level risk exposure grid
- `getSiteRiskScore(siteId)` — composite score from incident severity, near-miss frequency, open risk items, barrier health

**Risk Score Formula (MVP)**
```
RiskScore(site) =
  w1 × NormalisedIncidentSeverity
  + w2 × NormalisedNearMissFrequency
  + w3 × NormalisedOpenRiskCount
  + w4 × (1 − NormalisedBarrierHealthScore)
```
- Weights (w1–w4) are configuration-driven; default equal weighting for MVP
- Score range: 0 (lowest risk) to 100 (highest risk)
- Score labelled as partial/data-quality constrained when any contributing data category has quality issues

**Risk Dashboard UI**
- Date range picker, site/asset filter
- Incident summary card: total count, breakdown by severity
- Near-miss summary card: total count, trend vs. prior period
- Risk heatmap: grid of sites × risk level (colour-coded Low/Medium/High/Critical)
- Site risk score card: score value, contributing factor breakdown, data quality label where applicable
- Drill-down: selecting a site risk score shows the supporting incidents, near misses, open risks, and barrier signals

---

### 2.4 AI Copilot for HSE (Epic 4)

**RAG / Recommendation Engine**
- Query flow:
  1. User submits natural language question
  2. Query is embedded and matched against the vector index
  3. Top-k relevant HSE records retrieved
  4. Prompt constructed with retrieved context + predefined recommendation rules
  5. LLM generates response grounded in retrieved records
  6. Response returned with cited source records and any applicable recommended actions

- Recommended actions are rule-based (predefined in configuration); the LLM does not invent actions
- Responses clearly label: **Observed** (factual from records) vs **Recommended** (rule-based action)
- When queried data is outside MVP scope: response states the limitation and suggests the closest supported question

**AI Copilot UI**
- Chat-style input panel available from the cockpit sidebar
- Response area shows: answer text, cited record references (source category, site, date), recommended actions (if applicable)
- "Observed / Recommended" badge on each response section
- Unsupported query: friendly message stating what is not available and what can be asked instead

**Sample Supported Queries**
| Query | Expected behaviour |
|---|---|
| "Show barriers at risk in Refinery X" | Lists at-risk barriers for that site with status and evidence |
| "What incidents occurred this month?" | Summarises incidents for current calendar month, highlights severity patterns |
| "Are there near misses linked to Barrier Y?" | Retrieves near misses referencing the same asset as Barrier Y |
| "What actions are recommended for degraded barriers?" | Returns rule-based recommended actions for Amber/Red barriers |

---

### 2.5 Executive Cockpit (Epic 5)

**Executive API / Service**
- Aggregates from Barrier Service, Incident Service, Risk Score Service, and Compliance Service
- `getExecutiveKPIs()` — returns portfolio-level KPI snapshot
- `getOpenCriticalRisks()` — risks with severity = Critical that are unresolved
- `getBarrierHealthScore()` — portfolio-wide weighted barrier health percentage
- `getComplianceSummary()` — counts of sites in Compliant / Non-Compliant / Unknown status

**Executive Cockpit UI**
- KPI tiles: Barrier Health Score, Open Critical Risks, Incident Count (MTD), Compliance Rate
- Open Critical Risks list: site, risk description, age (days open)
- Barrier health score gauge/indicator with colour band
- Compliance summary: Compliant / Non-Compliant / Unknown counts with site drill-down
- Designed for 3-minute review: no deep drill-down required on this view
- All KPIs labelled when impacted by data quality constraints

---

## 3. Data Model

### 3.1 Core Tables

**sites**
```
site_id          UUID PK
site_name        VARCHAR NOT NULL
region           VARCHAR
created_at       TIMESTAMP
```

**assets**
```
asset_id         UUID PK
site_id          UUID FK → sites
asset_name       VARCHAR NOT NULL
asset_type       VARCHAR
created_at       TIMESTAMP
```

**critical_barriers**
```
barrier_id       UUID PK
site_id          UUID FK → sites
asset_id         UUID FK → assets (nullable)
barrier_name     VARCHAR NOT NULL
barrier_type     VARCHAR
criticality_rank INTEGER
is_active        BOOLEAN
created_at       TIMESTAMP
```

**barrier_health_observations**
```
observation_id   UUID PK
barrier_id       UUID FK → critical_barriers
observed_at      DATE NOT NULL
rag_status       ENUM('GREEN','AMBER','RED') NOT NULL
condition_score  DECIMAL(5,2)
notes            TEXT
source_category  VARCHAR NOT NULL
data_quality_status ENUM('VALID','FLAGGED','CONFLICT')
ingested_at      TIMESTAMP
```

**incidents**
```
incident_id      UUID PK
site_id          UUID FK → sites
asset_id         UUID FK → assets (nullable)
incident_date    DATE NOT NULL
severity         ENUM('LOW','MEDIUM','HIGH','CRITICAL') NOT NULL
incident_type    VARCHAR
description      TEXT
source_category  VARCHAR NOT NULL
data_quality_status ENUM('VALID','FLAGGED')
ingested_at      TIMESTAMP
```

**near_misses**
```
near_miss_id     UUID PK
site_id          UUID FK → sites
asset_id         UUID FK → assets (nullable)
event_date       DATE NOT NULL
potential_severity ENUM('LOW','MEDIUM','HIGH','CRITICAL')
description      TEXT
source_category  VARCHAR NOT NULL
data_quality_status ENUM('VALID','FLAGGED')
ingested_at      TIMESTAMP
```

**maintenance_records**
```
maintenance_id   UUID PK
asset_id         UUID FK → assets
site_id          UUID FK → sites
maintenance_date DATE NOT NULL
activity_type    VARCHAR
outcome          VARCHAR
notes            TEXT
source_category  VARCHAR NOT NULL
data_quality_status ENUM('VALID','FLAGGED')
ingested_at      TIMESTAMP
```

**risk_items**
```
risk_id          UUID PK
site_id          UUID FK → sites
asset_id         UUID FK → assets (nullable)
barrier_id       UUID FK → critical_barriers (nullable)
risk_description TEXT NOT NULL
severity         ENUM('LOW','MEDIUM','HIGH','CRITICAL') NOT NULL
status           ENUM('OPEN','CLOSED','MONITORING')
identified_at    DATE
resolved_at      DATE (nullable)
```

**compliance_status**
```
compliance_id    UUID PK
site_id          UUID FK → sites
period_start     DATE
period_end       DATE
status           ENUM('COMPLIANT','NON_COMPLIANT','UNKNOWN')
notes            TEXT
assessed_at      TIMESTAMP
```

**data_quality_log**
```
log_id           UUID PK
source_category  VARCHAR NOT NULL
source_record_ref VARCHAR
field_name       VARCHAR
issue_description TEXT NOT NULL
ingestion_timestamp TIMESTAMP NOT NULL
```

---

## 4. API Design

### 4.1 Barrier Endpoints

```
GET  /api/v1/barriers
     ?siteId=&assetId=&status=
     → BarrierSummary[]

GET  /api/v1/barriers/{barrierId}/trend
     ?periodDays=30
     → BarrierTrendPoint[]

GET  /api/v1/barriers/degraded
     ?siteId=
     → DegradedBarrier[]
```

### 4.2 Incident & Risk Endpoints

```
GET  /api/v1/incidents/summary
     ?siteId=&assetId=&from=&to=
     → IncidentSummary

GET  /api/v1/near-misses/summary
     ?siteId=&assetId=&from=&to=
     → NearMissSummary

GET  /api/v1/risk/heatmap
     ?period=30d
     → RiskHeatmapRow[]

GET  /api/v1/risk/score/{siteId}
     → SiteRiskScore
```

### 4.3 AI Copilot Endpoint

```
POST /api/v1/copilot/query
     Body: { "question": "string" }
     → CopilotResponse {
         answer: string,
         citations: SourceRecord[],
         recommendedActions: RecommendedAction[],
         dataScope: "in_scope" | "out_of_scope" | "partial"
       }
```

### 4.4 Executive Endpoints

```
GET  /api/v1/executive/kpis           → ExecutiveKPIs
GET  /api/v1/executive/critical-risks → CriticalRisk[]
GET  /api/v1/executive/barrier-health → BarrierHealthScore
GET  /api/v1/executive/compliance     → ComplianceSummary
```

---

## 5. Non-Functional Considerations

| Concern | MVP Approach |
|---|---|
| **Accessibility** | WCAG 2.1 AA minimum; keyboard navigation, sufficient colour contrast, screen-reader labels on all RAG indicators |
| **Security** | Parameterised queries throughout; no secrets in code; environment variables for connection strings and API keys |
| **Data freshness** | Batch import; UI shows last ingestion timestamp on all views; stale data labelled when beyond configured threshold |
| **Scalability** | MVP targets pilot scope (1–3 sites); architecture supports horizontal scaling of API and ingestion layers for future growth |
| **Resilience** | Ingestion failures are logged and retried; partial data availability surfaces quality labels rather than silent gaps |
| **Observability** | Structured logging on ingestion pipeline; API response times logged; data quality metrics tracked over time |

---

## 6. Constraints & Decisions

| Decision | Rationale |
|---|---|
| Batch ingestion only | Streaming is out of scope for MVP; simplifies data layer and reduces delivery risk |
| Configuration-driven RAG thresholds | Thresholds are business decisions; externalising them avoids code changes when HSE stakeholders adjust values |
| Conservative status on conflict | Safety-critical context requires the most cautious interpretation when data signals conflict |
| Predefined recommendation rules only | Autonomous rule generation is out of scope; rules are authored by HSE SMEs and stored in configuration |
| Vector index co-located with relational store | Simplifies MVP deployment; can be separated into a dedicated vector DB in post-MVP if query volume warrants it |
