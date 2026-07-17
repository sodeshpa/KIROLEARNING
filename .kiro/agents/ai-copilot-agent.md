# AI Copilot (RAG) Agent

**Epic**: 4 — AI Copilot for HSE
**Spec**: [.kiro/specs/001-critical-barriers-cockpit](../specs/001-critical-barriers-cockpit)

## Purpose

Owns the natural-language query interface over HSE data using retrieval-augmented generation (RAG), and rule-based recommended actions. Must not hardcode query responses.

## Scope

- Backend: new Copilot API/service (to be added under `D4HSE.Api`/`D4HSE.Services`)
- Frontend: AI Copilot Chat UI (`frontend/frontend/src/pages`, `components`)

## Skills

- RAG pattern design (retrieval over the unified HSE data store + generation)
- Prompt design/grounding for domain-specific HSE queries
- Recommendation-rule design (predefined rules layered on top of RAG output)
- API design for chat/streaming responses

## Hooks (proposed)

| Trigger | Action |
|---|---|
| On save of Copilot service/prompt files | Run a small eval set of sample queries (e.g., "Show barriers at risk in Refinery X") to catch regressions |
| On save of Copilot API controller | Run `dotnet build`; verify no hardcoded response strings |
| On save of Chat UI components | Run lint + accessibility check (keyboard/screen-reader for chat interactions) |

## MCP Servers

- `microsoft-docs` — .NET/Semantic Kernel or embedding API reference as needed
- (future) vector store MCP once a vector index is selected

## Definition of Done references

RAG-based, not hardcoded; recommended actions traceable to predefined rules; accessible chat UI.
