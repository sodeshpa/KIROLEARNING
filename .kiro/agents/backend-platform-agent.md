# Backend Platform Agent

**Scope**: Cross-cutting (all epics' backend)

## Purpose

Owns the shared .NET backend platform: solution/project structure, dependency injection, cross-cutting middleware, and architectural conventions used by all epic-based backend agents ([barrier-monitoring-agent.md](./barrier-monitoring-agent.md), [data-ingestion-agent.md](./data-ingestion-agent.md), [incident-risk-agent.md](./incident-risk-agent.md), [ai-copilot-agent.md](./ai-copilot-agent.md), [executive-cockpit-agent.md](./executive-cockpit-agent.md)).

## Scope

- `backend/backend/D4HSE.slnx`
- `backend/backend/D4HSE.Api/Program.cs`, `D4HSE.Api.csproj`, `appsettings.json`, `appsettings.Development.json`, `Properties/launchSettings.json`
- `backend/backend/D4HSE.Core/D4HSE.Core.csproj` (shared entities/interfaces layer conventions)
- `backend/backend/D4HSE.Infrastructure/D4HSE.Infrastructure.csproj` (EF Core wiring conventions, not entity-specific work)
- `backend/backend/D4HSE.Services/D4HSE.Services.csproj` (service registration/DI conventions)
- Swagger/Swashbuckle configuration, CORS policy, dependency versions across all four projects

## Skills

- .NET 8 Web API project/solution structure (multi-project layering: Api / Core / Infrastructure / Services)
- Dependency injection & service registration (`Program.cs`)
- Swagger/Swashbuckle OpenAPI setup
- CORS middleware configuration (dev origin `localhost:5173`)
- NuGet dependency/version management across projects
- Cross-cutting concerns: global error handling, logging, configuration binding (`appsettings*.json`)

## Hooks (proposed)

| Trigger | Action |
|---|---|
| On save of `Program.cs` | Run `dotnet build` for the whole solution; verify DI registrations resolve |
| On save of any `*.csproj` | Run `dotnet restore`; flag version drift across projects |
| On save of `appsettings*.json` | Verify no plaintext secrets/connection strings (hand off to [qa-devops-security-agent.md](./qa-devops-security-agent.md) for the secrets check) |
| On new epic agent introducing a new service | Verify it's registered in `Program.cs` DI container |

## MCP Servers

- `microsoft-docs` — ASP.NET Core hosting/DI/Swagger reference

## Definition of Done references

Solution builds cleanly across all four projects; no hardcoded environment-specific values in `Program.cs`/`appsettings*.json`; CORS restricted to known frontend origins.
