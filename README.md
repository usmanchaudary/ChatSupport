## Running

```bash
dotnet restore && dotnet build && dotnet test
dotnet run --project src/ChatSupport.Api
```

Swagger at `http://localhost:5080/swagger`. The `/status` endpoint is useful for poking around manually — dumps active team, queue depth, and per-agent load.

## Endpoints

- `POST /sessions` → 201 (session queued) or 503 (refused, no capacity)
- `POST /sessions/{id}/poll` → 200 while active, 410 when it goes inactive, 404 if it never existed

## Layout

```
src/
  ChatSupport.Domain           entities, capacity math, assignment logic
  ChatSupport.Application      queue, session registry, coordinator, monitor
  ChatSupport.Infrastructure   DI wiring, hosted services, config
  ChatSupport.Api              controllers
tests/
  ChatSupport.UnitTests
  ChatSupport.IntegrationTests
```

Agent rosters are hardcoded in `ProductionTeams.cs`. Shift times, office hours, and coordinator/monitor tick rates are all in `appsettings.json`.
