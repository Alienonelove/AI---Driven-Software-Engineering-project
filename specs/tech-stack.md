# Tech Stack

This stack is fixed. Change it only after an explicit decision by the project
owner, recorded in the decision log below before any code changes.

## Stack

- **Backend:** C#, .NET 10, ASP.NET Core Web API
- **Database:** PostgreSQL, with EF Core and the Npgsql provider
- **Frontend:** React, TypeScript, Vite
- **Backend tests:** xUnit, with Testcontainers for real PostgreSQL
- **Frontend tests:** Vitest and Testing Library
- **Login:** ASP.NET Core cookie authentication
- **Automation:** n8n, alerting through Telegram
- **MCP server:** the official C# MCP SDK
- **Ask:** PostgreSQL full-text search and the Claude API
- **Local setup:** Docker Compose
- **Hosting:** one DigitalOcean server running Docker Compose
- **Infrastructure:** Terraform
- **CI/CD:** GitHub Actions

## Rules for every layer

### Backend

- Business rules and permission checks live in the backend, never only in React.
- Validate all input. Return clear errors with the right HTTP status code.
- Every endpoint requires login unless its spec says it is public.
- Customers can never read or change another customer's ticket.
- `GET /health` reports whether the API and database are working.

### Database

- At least 5 tables of our own: users, tickets, comments, articles and tags,
  plus the join tables `ticket_tags` and `article_tags`.
- Every schema change is an EF Core migration. Never edit the schema by hand,
  and never edit a migration that is already merged.
- Seed data is fake and contains no real passwords or personal data.

### Login

- Store passwords only as hashes, using the ASP.NET Core password hasher.
- Keep the session in a secure, HTTP-only, SameSite cookie. Never put login
  tokens in browser storage.
- Protect requests that change data against cross-site request forgery.

### Frontend

- Use TypeScript strict mode and function components.
- Get data only through the backend API, using one shared API client.
- Every page that loads data has loading, error and empty states.
- Hiding a button is not security: the backend must refuse the action too.

### n8n

- The backend calls an n8n webhook, protected by a shared secret.
- A failed alert is logged and never stops a ticket from being saved.
- Commit the workflow export to the repository without credentials.

### MCP server

- Tools: search tickets, create ticket, update ticket.
- Tools use the same backend rules and permissions as the web app.
- Access requires a secret token that is never committed.

### Ask

- Search only published articles, on the server.
- Give Claude only the question and the articles found.
- Every answer shows links to its source articles. If search finds nothing,
  say so without calling Claude.
- Tests use a fake AI client, so CI needs no API key.

### Tests and CI

- Every phase tests the backend logic it adds. Phases without backend logic
  check their results through `validation.md`.
- Database tests run against real PostgreSQL, not an in-memory replacement.
- From the Phase 1 setup PR onward, CI builds the app and runs all tests on
  every pull request. A pull request with failing checks is not merged.

### Deployment

- Terraform creates all hosting. Nothing is created by hand in the console,
  except the account and its access token.
- Keep Terraform state out of git, because it can contain secrets.
- From Phase 9, every merge to `main` deploys and then checks `/health`.
- The public site uses HTTPS. PostgreSQL is not reachable from the internet.

### Secrets

- Never commit a secret or paste one into a chat with an agent.
- Use `.env` locally and GitHub Actions secrets in CI. Commit only
  `.env.example`, with placeholder values.

### Dependencies

- Pin versions. Add a library only when the phase plan names it and says why.

## Decision log

Add new decisions at the end. Do not rewrite old ones.

1. **2026-12-28, initial stack:** the stack above was approved by the project
   owner.
2. **2026-12-28, full-text search for Ask:** the course accepts any kind of RAG,
   including full-text. It needs no embedding model or vector database.
3. **2026-12-28, test CI starts in Phase 1:** the course requires tests on every
   pull request. Deployment stays in Phase 9.
4. **2026-12-29, Testcontainers for backend tests:** each test run starts its own
   PostgreSQL container, the same way locally and in CI. It needs Docker running.
5. **2026-12-29, Vitest and Testing Library for frontend tests:** the first stack
   named no frontend test tool. Vitest uses the same config as Vite.
