# Phase 1b: Setup - Requirements

## Goal

The backend, React app and PostgreSQL run locally, and CI runs the tests on
every pull request. Later phases build on this base.

## What it must do

### Database

- Docker Compose runs one service, PostgreSQL, with a pinned version.
- Data survives a restart, in a named volume.
- The port is reachable only from the developer's own machine.
- The database name, user, password and port come from `.env`. The repository
  contains only `.env.example`, with placeholder values.

### Backend

- An ASP.NET Core Web API on .NET 10 in `backend/`, run with `dotnet run`.
- It reads the same `.env` values as Docker Compose, so the password is set in
  one place. Real environment variables win over `.env`.
- `GET /health` is public and checks the database with a real query.

| Situation | Status | Body |
| --- | --- | --- |
| API and database work | 200 | `{"status":"Healthy","checks":{"api":"Healthy","database":"Healthy"}}` |
| Database is down | 503 | `{"status":"Unhealthy","checks":{"api":"Healthy","database":"Unhealthy"}}` |

- The API starts even if the database is down, and `/health` recovers when the
  database returns, without restarting the API.
- With the database down, `/health` answers within 5 seconds.
- The response never contains error details, a host name or a password. Details
  go to the server log.

### Frontend

- A React and TypeScript app in `frontend/`, made with Vite, in strict mode.
- One page calls `/health` through one shared API client and shows:
  - **Loading:** the check is still running.
  - **Healthy:** the API and database both work.
  - **Database problem:** the API answered 503.
  - **API unreachable:** no valid answer came back.
- The page has no empty state, because a health check always has a result.
- In development, Vite forwards `/health` to the API, so no CORS setup is needed.

### CI

- GitHub Actions runs on every pull request, with one backend and one frontend job.
- Each job builds its app and runs its tests. Any failure fails the check.
- CI needs no secrets.

## Decisions

Approved by the project owner on 2026-12-29:

- Docker Compose runs only PostgreSQL. Dockerfiles for the apps wait for Phase 9.
- `/health` returns 503 when the database is down.
- Backend tests use Testcontainers, with real PostgreSQL locally and in CI.
- Frontend tests use Vitest and Testing Library.

## Out of scope

- EF Core, tables, migrations and seed data (Phase 2)
- Login, roles and protected routes (Phase 3)
- Page routing, styling and any other page
- n8n, the MCP server and Ask
- Deployment, Terraform and Dockerfiles for the apps (Phase 9)
- Linters, code coverage and browser tests
