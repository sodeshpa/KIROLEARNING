# D4HSE Agent Team

This folder documents the virtual team of specialized AI agents used for vibe-coding this project with Kiro/Copilot. It is a project convention (not a native Kiro feature) that complements:

- `.kiro/steering/` — shared project context and coding standards
- `.kiro/specs/` — per-epic requirements, design, and tasks
- `.kiro/settings/mcp.json` — MCP server configuration used by these agents

Each agent below owns a slice of the codebase, mapped to an MVP epic (see [project-overview.md](../steering/project-overview.md)) or a cross-cutting concern. When working on a task, load the relevant agent file for scope, skills, hooks, and MCP context.

## Agent Index

| Agent | File | Scope | Epic |
|---|---|---|---|
| Barrier Monitoring Agent | [barrier-monitoring-agent.md](./barrier-monitoring-agent.md) | Barrier RAG status, degradation alerts, trending | Epic 1 |
| Data Ingestion Agent | [data-ingestion-agent.md](./data-ingestion-agent.md) | EF Core data layer, ingestion, data quality | Epic 2 |
| Incident & Risk Agent | [incident-risk-agent.md](./incident-risk-agent.md) | Incidents, near misses, risk heatmap/scoring | Epic 3 |
| AI Copilot (RAG) Agent | [ai-copilot-agent.md](./ai-copilot-agent.md) | Natural language query, RAG, recommendations | Epic 4 |
| Executive Cockpit Agent | [executive-cockpit-agent.md](./executive-cockpit-agent.md) | KPI dashboard, compliance summary | Epic 5 |
| Backend Platform Agent | [backend-platform-agent.md](./backend-platform-agent.md) | Solution/project structure, DI, Swagger, CORS, shared conventions | Cross-cutting |
| Frontend/UX Agent | [frontend-ux-agent.md](./frontend-ux-agent.md) | React/Vite UI, accessibility, shared components | Cross-cutting |
| QA & DevOps/Security Agent | [qa-devops-security-agent.md](./qa-devops-security-agent.md) | Tests, CI hygiene, OWASP/secrets checks | Cross-cutting |

## Conventions

- **Skills**: technologies/patterns the agent is expected to apply correctly.
- **Hooks**: suggested Kiro agent hooks (file-watcher triggers) that should invoke this agent's checks. These are proposals to wire up under `.kiro/hooks/` when ready — not yet active.
- **MCP servers**: Model Context Protocol servers the agent should use for grounding/tooling, configured in [.kiro/settings/mcp.json](../settings/mcp.json).
