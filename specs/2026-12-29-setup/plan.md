# Phase 1b: Setup - Plan

Each group ends with its checks run and one local commit, using the message shown.
The project owner pushes.

## 1. Record decisions

1. Add Testcontainers, and Vitest with Testing Library, to the stack and the
   decision log in `specs/tech-stack.md`.

Commit: `Record test tool decisions`

## 2. PostgreSQL in Docker

1. Add `.env.example` with `POSTGRES_DB`, `POSTGRES_USER`, `POSTGRES_PASSWORD`
   and `POSTGRES_PORT`.
2. Add `compose.yaml` with a `db` service: pinned `postgres:18.x` image, named
   volume, health check, and a port bound to `127.0.0.1`.
3. Check that the database starts and reports healthy.

Commit: `Add PostgreSQL in Docker Compose`

## 3. Backend with the health endpoint

1. Add `global.json` to pin the .NET 10 SDK.
2. Create `backend/` with a solution, `src/HelpHub.Api` and
   `tests/HelpHub.Api.Tests`. Remove the template's sample code.
3. Load `.env` in development and build the connection string from it.
4. Add a database health check that runs `SELECT 1` with a short timeout.
5. Add `GET /health` with the JSON format in `requirements.md`. The API listens
   on `http://localhost:5080`.
6. Test: 200 with a real database, 503 with an unreachable one, and no error
   details in the 503 body.

Commit: `Add API with health endpoint and tests`

## 4. React health page

1. Create `frontend/` from the Vite React and TypeScript template. Remove the
   sample code and the linter. Pin the Node version.
2. Forward `/health` to `http://localhost:5080` in the Vite config.
3. Add the shared API client and the health page.
4. Test the four states with fake API responses: loading, healthy, database
   problem and API unreachable.

Commit: `Add React health page and tests`

## 5. CI

1. Add `.github/workflows/ci.yml`, run on `pull_request`, with read-only
   permissions.
2. Backend job: restore, build and test. Testcontainers uses the runner's Docker.
3. Frontend job: `npm ci`, type-check and build, then test.
4. Run the same commands locally. The workflow itself first runs when the
   project owner opens the pull request.

Commit: `Add CI for pull requests`

## 6. Document the commands

1. Fill in **Commands** in `CLAUDE.md`: start, test and stop.
2. Add a short local setup section to `README.md`.
3. Follow those steps once from a clean state.

Commit: `Document local setup and commands`

## 7. Close the phase

Only after the project owner confirms that the checks in `validation.md` pass:

1. Check off Phase 1b and Phase 1 in `specs/roadmap.md`.
2. Update any spec that no longer matches the code.

Commit: `Mark Phase 1b done`

## Libraries added

Exact versions are pinned when each library is installed.

Backend:

- `Npgsql`: connects to PostgreSQL. EF Core will use it from Phase 2.
- `DotNetEnv`: reads `.env`, which .NET does not do itself.
- `xunit`, `xunit.runner.visualstudio` and `Microsoft.NET.Test.Sdk`: write and
  run the tests.
- `Microsoft.AspNetCore.Mvc.Testing`: runs the API inside a test.
- `Testcontainers.PostgreSql`: starts a real PostgreSQL for the tests.

Frontend:

- `react`, `react-dom`, `typescript`, `vite`, `@vitejs/plugin-react` and the
  React and Node type packages: come with the Vite template.
- `vitest`: runs the tests, using the Vite config.
- `@testing-library/react`, with its peer `@testing-library/dom`: renders the
  page in tests and finds text as a user would.
- `jsdom`: gives the tests a browser-like page.
