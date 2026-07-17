# Implementation Tasks: Critical Barriers Cockpit

**Feature Branch**: `001-critical-barriers-cockpit`
**Status**: Draft
**Last Updated**: 2026-07-12

---

## Delivery Phases

Tasks are sequenced across three delivery phases within the 8–12 week MVP window:

- **Phase 1 (Weeks 1–3)**: Foundation — data model, ingestion pipeline, validation
- **Phase 2 (Weeks 4–7)**: Core cockpits — barrier monitoring, incident & risk dashboard
- **Phase 3 (Weeks 8–10)**: Advanced capabilities — AI Copilot, executive cockpit
- **Phase 4 (Weeks 11–12)**: Integration, hardening, and pilot validation

---

## Phase 1: Unified HSE Data Foundation (Epic 2)

### TASK-001 — Data Model & Database Setup
**Epic**: 2 | **FRs**: FR-005, FR-006 | **Priority**: P1

- [ ] Define and create database schema for: `sites`, `assets`, `critical_barriers`, `barrier_health_observations`, `incidents`, `near_misses`, `maintenance_records`, `risk_items`, `compliance_status`, `data_quality_log`
- [ ] Apply status/severity ENUM constraints per entity
- [ ] Create foreign key relationships and indexes on `site_id`, `asset_id`, `barrier_id`, `observed_at`/`incident_date`
- [ ] Create database migration scripts (version-controlled)
- [ ] Seed reference data: at least one pilot site and associated assets

**Done when**: All tables created via migration; seed data loads cleanly; schema reviewed against design.md entities.

---

### TASK-002 — Ingestion Pipeline — Barrier Inspections
**Epic**: 2 | **FRs**: FR-005, FR-006, FR-007 | **Priority**: P1

- [ ] Implement scheduled batch importer for barrier inspection source records
- [ ] Map source fields to `barrier_health_observations` canonical model
- [ ] Integrate Data Validator: required fields, site/asset reference check, date consistency, RAG status enum check
- [ ] Write valid records to `barrier_health_observations`; write failures to `data_quality_log` with business-readable messages
- [ ] Expose last-ingestion timestamp for display in UI

**Done when**: Valid inspection records persist correctly; invalid records produce readable quality log entries; no valid records are silently dropped.

---

### TASK-003 — Ingestion Pipeline — Incidents & Near Misses
**Epic**: 2 | **FRs**: FR-005, FR-006, FR-007 | **Priority**: P1

- [ ] Implement batch importer for incident and near-miss source records
- [ ] Map to `incidents` and `near_misses` tables with correct severity enum mapping
- [ ] Apply Data Validator: required fields (incident_date, site_id, severity), date consistency, status enums
- [ ] Write failures to `data_quality_log`
- [ ] Ensure near misses are stored and queryable separately from incidents

**Done when**: Incidents and near misses ingest into separate tables; validation failures logged; combined risk queries return both categories correctly.

---

### TASK-004 — Ingestion Pipeline — Asset Maintenance Records
**Epic**: 2 | **FRs**: FR-005, FR-006, FR-007 | **Priority**: P1

- [ ] Implement batch importer for asset maintenance records
- [ ] Map to `maintenance_records` canonical model
- [ ] Apply Data Validator: required fields (asset_id, maintenance_date, activity_type), asset reference check
- [ ] Write failures to `data_quality_log`

**Done when**: Maintenance records ingest and are queryable by asset and date; invalid records logged with clear messages.

---

### TASK-005 — Data Quality API & UI Indicator
**Epic**: 2 | **FRs**: FR-007, FR-018, FR-019 | **Priority**: P1

- [ ] Implement `GET /api/v1/data-quality/summary` endpoint returning counts of valid/flagged records by category and site
- [ ] Return `data_quality_status` on all entity responses so UI can surface quality labels
- [ ] Implement quality indicator banner component in UI (shown when one or more contributing records are flagged)
- [ ] Implement partial/stale metric label component (shown when data category is absent or beyond freshness threshold)

**Done when**: A metric sourced from flagged records displays a visible quality label; a metric with missing data shows a "partial" indicator rather than a zero.

---

## Phase 2: Critical Barriers Cockpit & Risk Dashboard (Epics 1 & 3)

### TASK-006 — Barrier Service
**Epic**: 1 | **FRs**: FR-001, FR-002, FR-003, FR-004 | **Priority**: P1

- [ ] Implement `getBarriersByContext(siteId?, assetId?)` — returns barriers sorted by criticality_rank with current RAG status
- [ ] Implement `getBarrierTrend(barrierId, periodDays)` — returns ordered health observations for sparkline
- [ ] Implement `getDegradedBarriers(siteId?)` — barriers where latest RAG status is worse than prior observation
- [ ] Apply conservative conflict rule: when multiple same-period observations conflict, use highest severity RAG status and set `data_quality_status = CONFLICT`
- [ ] Load RAG thresholds from configuration (not hardcoded)

**Done when**: Unit tests confirm correct RAG derivation, degradation detection, and conflict resolution for representative test cases.

---

### TASK-007 — Barrier Cockpit UI
**Epic**: 1 | **FRs**: FR-001, FR-002, FR-003, FR-004, FR-017 | **Priority**: P1

- [ ] Build site/asset cascading filter bar
- [ ] Build barrier list component: name, site/asset, RAG badge, trend arrow (↑ ↓ →), last assessed date
- [ ] Highlight degraded barriers: Amber/Red background + degradation flag icon
- [ ] Add trend sparkline per barrier (last N observations, configurable N)
- [ ] Add data quality indicator banner (from TASK-005 component)
- [ ] Implement empty states:
  - "No barriers found for this site/asset selection"
  - "Data unavailable for this period" (distinct from no-activity)
- [ ] Ensure all RAG colour indicators have accessible text labels (not colour-only)
- [ ] Keyboard navigation through barrier list

**Done when**: AC-001-1, AC-001-2, AC-001-3 pass in manual walkthrough; WCAG colour contrast checked on RAG badges.

---

### TASK-008 — Incident Service
**Epic**: 3 | **FRs**: FR-008, FR-009, FR-011 | **Priority**: P2

- [ ] Implement `getIncidentSummary(siteId?, assetId?, fromDate, toDate)` — total count + breakdown by severity
- [ ] Implement `getNearMissSummary(siteId?, assetId?, fromDate, toDate)` — count + trend vs prior period
- [ ] Implement `getSiteRiskScore(siteId)` — composite score using configurable weights; return contributing factor breakdown
- [ ] Label score as partial when any contributing data category has quality issues

**Done when**: Unit tests confirm score calculation for known inputs; partial label returned when a contributing category is absent.

---

### TASK-009 — Risk Heatmap Service
**Epic**: 3 | **FRs**: FR-010, FR-011 | **Priority**: P2

- [ ] Implement `getRiskHeatmap(period)` — returns site-level risk exposure rows with Low/Medium/High/Critical banding
- [ ] Risk banding thresholds are configuration-driven
- [ ] Sites with higher incident severity/frequency appear at higher risk levels than lower-exposure sites

**Done when**: AC-003-2 test case passes — a site with injected high-severity incidents scores higher than a low-exposure site.

---

### TASK-010 — Incident & Risk Dashboard UI
**Epic**: 3 | **FRs**: FR-008, FR-009, FR-010, FR-011, FR-017, FR-018, FR-019 | **Priority**: P2

- [ ] Build date range picker and site/asset filter
- [ ] Build incident summary card: total count, severity breakdown
- [ ] Build near-miss summary card: total count, trend vs prior period
- [ ] Build risk heatmap grid: sites × risk band (colour-coded with accessible text labels)
- [ ] Build site risk score card: score value, contributing factor breakdown, data quality label
- [ ] Drill-down: selecting a site risk score shows supporting incidents, near misses, open risks, and barrier signals
- [ ] Keyboard navigation and screen-reader accessible on all interactive elements

**Done when**: AC-003-1, AC-003-2, AC-003-3 pass in manual walkthrough.

---

## Phase 3: AI Copilot & Executive Cockpit (Epics 4 & 5)

### TASK-011 — Vector Index for RAG
**Epic**: 4 | **FRs**: FR-012, FR-013 | **Priority**: P2

- [ ] Generate text embeddings for ingested HSE records (barrier observations, incidents, near misses, maintenance notes)
- [ ] Store embeddings in vector index co-located with relational store
- [ ] Re-index on each batch ingestion run
- [ ] Implement `semanticSearch(query, topK)` function returning ranked HSE record matches

**Done when**: Semantic search returns relevant barrier/incident records for sample queries; index updates after a new ingestion run.

---

### TASK-012 — Recommendation Rules Engine
**Epic**: 4 | **FRs**: FR-014, FR-015 | **Priority**: P2

- [ ] Define predefined recommendation rules in configuration (e.g., "if barrier = RED → recommend immediate inspection", "if near-miss rate increases → escalate to site manager")
- [ ] Implement rule matcher: given retrieved HSE context, identify applicable rules
- [ ] Return matched rules as `RecommendedAction[]` with rule label, suggested action text, and triggering condition
- [ ] Rules must be externally configurable without code changes

**Done when**: AC-004-3 sample scenario returns at least one recommended action for a RED barrier; recommended actions are clearly distinct from factual observations in the response.

---

### TASK-013 — AI Copilot API
**Epic**: 4 | **FRs**: FR-012, FR-013, FR-014, FR-015 | **Priority**: P2

- [ ] Implement `POST /api/v1/copilot/query`
- [ ] Query flow: embed question → semantic search → build prompt with retrieved context + applicable rules → call LLM → parse response
- [ ] Response schema: `{ answer, citations: SourceRecord[], recommendedActions: RecommendedAction[], dataScope }`
- [ ] Set `dataScope = out_of_scope` and return guidance message when question references data outside MVP categories
- [ ] Set `dataScope = partial` when retrieved records have quality flags
- [ ] LLM API key loaded from environment variable (never hardcoded)

**Done when**: AC-004-1 and AC-004-2 acceptance scenarios produce relevant, cited responses; out-of-scope query returns guidance message.

---

### TASK-014 — AI Copilot UI
**Epic**: 4 | **FRs**: FR-012, FR-013, FR-014, FR-015 | **Priority**: P2

- [ ] Build chat-style input panel in cockpit sidebar
- [ ] Display response with: answer text, citation list (source category, site, date), recommended actions section
- [ ] Apply "Observed" / "Recommended" badge to respective response sections
- [ ] Out-of-scope query: show friendly limitation message and suggest supported alternatives
- [ ] Keyboard accessible; focus management after response loads

**Done when**: All three AC-004 scenarios pass; "Observed" and "Recommended" sections are visually and semantically distinct.

---

### TASK-015 — Executive Service & API
**Epic**: 5 | **FRs**: FR-016, FR-017, FR-018, FR-019 | **Priority**: P3

- [ ] Implement `getExecutiveKPIs()` — Barrier Health Score, Open Critical Risks count, Incident Count MTD, Compliance Rate
- [ ] Implement `getOpenCriticalRisks()` — risk items with severity=CRITICAL and status=OPEN
- [ ] Implement `getBarrierHealthScore()` — portfolio-wide weighted percentage of GREEN barriers
- [ ] Implement `getComplianceSummary()` — Compliant/Non-Compliant/Unknown counts by site
- [ ] All KPIs carry data quality constraint labels where applicable
- [ ] Expose `GET /api/v1/executive/kpis`, `/critical-risks`, `/barrier-health`, `/compliance`

**Done when**: AC-005-1, AC-005-2, AC-005-3 acceptance scenarios satisfied with representative test data.

---

### TASK-016 — Executive Cockpit UI
**Epic**: 5 | **FRs**: FR-016, FR-019 | **Priority**: P3

- [ ] Build KPI tile row: Barrier Health Score, Open Critical Risks, Incident Count MTD, Compliance Rate
- [ ] Build Open Critical Risks list: site, description, days open
- [ ] Build barrier health score gauge with colour band (Green/Amber/Red)
- [ ] Build compliance summary: Compliant/Non-Compliant/Unknown counts with site drill-down
- [ ] Apply data quality constraint labels to impacted KPIs
- [ ] View designed for 3-minute review; no deep drill-down required
- [ ] Accessible: all colour indicators have text equivalents; keyboard navigable

**Done when**: AC-005-1, AC-005-2, AC-005-3 pass in manual walkthrough; executive can review all KPIs without operational support.

---

## Phase 4: Integration, Hardening & Pilot Validation

### TASK-017 — End-to-End Integration & Cross-View Consistency
**Epic**: All | **FRs**: FR-003, FR-016, FR-018 | **Priority**: P1

- [ ] Verify barrier degradation is visible in both operational cockpit (TASK-007) and executive cockpit (TASK-016)
- [ ] Verify data quality labels propagate consistently from ingestion (TASK-002–004) through API to UI
- [ ] Verify site filter applied in Barrier Cockpit is consistent with same filter in Risk Dashboard
- [ ] Verify Executive KPIs update when new records are ingested

**Done when**: Degradation scenario shows amber/red in both cockpit views; quality labels appear at every affected metric.

---

### TASK-018 — Accessibility Audit
**Epic**: All | **Priority**: P1

- [ ] Run automated accessibility checks (WCAG 2.1 AA) on all UI views
- [ ] Verify colour contrast ratios on RAG badges, risk heatmap, compliance indicators
- [ ] Verify keyboard navigation for: barrier list, filter controls, risk heatmap, AI Copilot chat, executive tiles
- [ ] Add `aria-label` attributes on all icon-only controls and colour-coded indicators
- [ ] Document known limitations for manual assistive-technology testing

**Done when**: No automated WCAG AA failures on primary views; all interactive elements reachable by keyboard.

---

### TASK-019 — Security Hardening
**Epic**: All | **Priority**: P1

- [ ] Audit all database queries for parameterisation (no string interpolation)
- [ ] Confirm no secrets, API keys, or connection strings in source code
- [ ] Confirm all environment variables documented in `.env.example` (with placeholder values only)
- [ ] Input validation on all API endpoints (reject unexpected field types, enforce length limits)
- [ ] LLM prompt construction reviewed to prevent prompt injection via user input

**Done when**: Code review confirms parameterised queries throughout; secrets audit passes; `.env.example` complete.

---

### TASK-020 — Pilot Validation & Success Criteria Check
**Epic**: All | **FRs**: All | **Priority**: P1

- [ ] Load representative pilot data for at least one site covering all three source categories
- [ ] Validate SC-001: HSE managers identify top at-risk barriers in < 2 minutes
- [ ] Validate SC-002: ≥ 90% of records accepted or flagged with readable quality issue
- [ ] Validate SC-003: ≥ 95% of degraded barriers highlighted in cockpit
- [ ] Validate SC-004: AI Copilot answers sample questions in < 1 minute each
- [ ] Validate SC-006: Executive KPIs reviewable in < 3 minutes
- [ ] Validate SC-007: Site risk ordering consistent for ≥ 90% of test cases
- [ ] Collect pilot user feedback (SC-005 target: ≥ 80% report improved posture understanding)
- [ ] Document any gaps vs. success criteria for post-MVP backlog

**Done when**: All measurable success criteria checked and results documented; gaps logged.

---

## Task Summary

| Task | Phase | Epic | Priority | FRs |
|---|---|---|---|---|
| TASK-001 Data Model & DB Setup | 1 | 2 | P1 | FR-005, FR-006 |
| TASK-002 Ingestion — Barrier Inspections | 1 | 2 | P1 | FR-005–007 |
| TASK-003 Ingestion — Incidents & Near Misses | 1 | 2 | P1 | FR-005–007 |
| TASK-004 Ingestion — Maintenance Records | 1 | 2 | P1 | FR-005–007 |
| TASK-005 Data Quality API & UI Indicator | 1 | 2 | P1 | FR-007, FR-018, FR-019 |
| TASK-006 Barrier Service | 2 | 1 | P1 | FR-001–004 |
| TASK-007 Barrier Cockpit UI | 2 | 1 | P1 | FR-001–004, FR-017 |
| TASK-008 Incident Service | 2 | 3 | P2 | FR-008, FR-009, FR-011 |
| TASK-009 Risk Heatmap Service | 2 | 3 | P2 | FR-010, FR-011 |
| TASK-010 Incident & Risk Dashboard UI | 2 | 3 | P2 | FR-008–011, FR-017–019 |
| TASK-011 Vector Index for RAG | 3 | 4 | P2 | FR-012, FR-013 |
| TASK-012 Recommendation Rules Engine | 3 | 4 | P2 | FR-014, FR-015 |
| TASK-013 AI Copilot API | 3 | 4 | P2 | FR-012–015 |
| TASK-014 AI Copilot UI | 3 | 4 | P2 | FR-012–015 |
| TASK-015 Executive Service & API | 3 | 5 | P3 | FR-016–019 |
| TASK-016 Executive Cockpit UI | 3 | 5 | P3 | FR-016, FR-019 |
| TASK-017 End-to-End Integration | 4 | All | P1 | FR-003, FR-016, FR-018 |
| TASK-018 Accessibility Audit | 4 | All | P1 | All |
| TASK-019 Security Hardening | 4 | All | P1 | All |
| TASK-020 Pilot Validation | 4 | All | P1 | All |
