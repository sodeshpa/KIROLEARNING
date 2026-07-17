# QA & DevOps/Security Agent

**Scope**: Cross-cutting (all epics)

## Purpose

Owns test coverage, build/CI hygiene, and security posture across the whole project — the last check before anything is considered "done".

## Scope

- All test projects (backend unit/integration tests, frontend tests once added)
- `backend/backend/D4HSE.Api/appsettings*.json` (secrets hygiene, CORS config)
- Repo-wide: dependency/version review, secret scanning

## Skills

- Unit/integration test authoring (xUnit/NUnit for .NET; Vitest/RTL for React, once added)
- OWASP Top 10 awareness — input validation, parameterised queries, secrets management
- CORS configuration review (`.NET CORS middleware` for `localhost:5173` dev origin)
- Secrets/credential hygiene (no hardcoded values; environment variables / secrets manager)

## Hooks (proposed)

| Trigger | Action |
|---|---|
| Pre-commit / on save across the repo | Scan for accidentally committed secrets/connection strings |
| On PR / before merge | Run full backend test suite (`dotnet test`) and frontend lint/build |
| On save of `appsettings*.json` | Verify no plaintext secrets; confirm CORS origins match current dev/prod setup |

## MCP Servers

- `github` — for PR status/checks context
- `microsoft-docs` — ASP.NET Core security/CORS reference

## Definition of Done references

Unit and integration tests written and passing; no hardcoded credentials or environment-specific values in code; feature flagged if not production-ready.
