# Phase 1b: Setup - Validation

The phase is done when every box is checked. The project owner runs these from
the repository root in PowerShell, with Docker Desktop running.

## Automated tests

All backend and frontend tests must pass, with none skipped.

- [ ] `dotnet test backend` passes. It covers:
  - 200 and the healthy body with a real PostgreSQL
  - 503 and the unhealthy body when the database is unreachable
  - no error details in the 503 body
- [ ] `npm --prefix frontend ci`, then `npm --prefix frontend test` passes. It
  covers the loading, healthy, database problem and API unreachable states.
- [ ] `npm --prefix frontend run build` passes with no type errors.

## Demo

1. Create `.env` if you do not have one, and set your own `POSTGRES_PASSWORD`:

   ```powershell
   Copy-Item .env.example .env
   ```

2. Start the database, then run the API and the React app in two terminals:

   ```powershell
   docker compose up -d --wait
   dotnet run --project backend/src/HelpHub.Api
   ```

   ```powershell
   npm --prefix frontend run dev
   ```

- [ ] The API answers directly. Expected status: **200**, with the healthy body.

  ```powershell
  curl.exe -i http://localhost:5080/health
  ```

- [ ] The API answers through the React dev server. Expected status: **200**, with
  the same body.

  ```powershell
  curl.exe -i http://localhost:5173/health
  ```

- [ ] `http://localhost:5173` shows a healthy API and database.

## Failure checks

- [ ] Stop the database. Expected status: **503** within 5 seconds, with the
  unhealthy body and no error details. After a reload, the page shows a database
  problem.

  ```powershell
  docker compose stop db
  curl.exe -i --max-time 5 http://localhost:5080/health
  ```

- [ ] Start the database again, without restarting the API. Expected status:
  **200**. After a reload, the page is healthy again.

  ```powershell
  docker compose up -d --wait
  curl.exe -i http://localhost:5080/health
  ```

- [ ] Stop the API with Ctrl+C. After a reload, the page shows that the API is
  unreachable.

## Security

- [ ] `git ls-files .env` prints nothing.
- [ ] `.env.example` contains only placeholder values.
- [ ] `docker compose ps` shows the database port on `127.0.0.1` only.

## CI

After the project owner pushes the branch and opens the pull request:

- [ ] The backend and frontend jobs both run and pass.
- [ ] The job logs show that the tests ran, not only the builds.

## Clean up

`docker compose down` stops the database and keeps its data.
