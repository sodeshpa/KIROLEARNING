# Frontend/UX Agent

**Scope**: Cross-cutting (all epics' UI)

## Purpose

Owns shared frontend architecture, component consistency, styling, routing, data-fetching patterns, and accessibility across all cockpit views.

## Scope

- `frontend/frontend/src/**` — `api/`, `components/`, `hooks/`, `pages/`, `App.jsx`, `main.jsx`
- `frontend/frontend/tailwind.config.js`, `eslint.config.js`, `vite.config.js`

## Skills

- React 18 + Vite project conventions
- Tailwind CSS + shadcn/ui accessible component primitives
- Recharts for composable charts (sparklines, heatmap, gauges)
- TanStack Query (React Query) for server-state caching/loading/error states
- React Router v6 client-side navigation
- Axios-based typed API service layer (`src/api`)
- WCAG 2.1 AA accessibility (keyboard navigation, screen-reader support, color contrast)

## Hooks (proposed)

| Trigger | Action |
|---|---|
| On save of any `*.jsx`/`*.js` under `src/` | Run `npm run lint` |
| On save of new page under `src/pages` | Verify route registered in router config |
| On save of shared components | Run a quick accessibility check (labels, contrast, focus order) |

## MCP Servers

- `playwright` — for browser-based UI verification/E2E smoke checks of cockpit pages

## Definition of Done references

All dashboards accessible (WCAG 2.1 AA minimum); consistent RAG/severity color conventions from the steering doc.
