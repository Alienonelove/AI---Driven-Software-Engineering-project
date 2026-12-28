# Roadmap

Finish one phase, with its tests, before starting the next. Each phase has its
own spec, branch and at least one merged pull request. A phase may be split into
several pull requests, but two phases are never combined.

**Deadline: 10 January 2027.** Aim to finish Phase 9 by 7 January, to leave time
for fixes.

A phase is checked off in its own pull request, once the user confirms its checks
pass.

## Phases

- [ ] **Phase 1: Constitution and setup** (two pull requests)
  - [x] 1a. Constitution: mission, tech stack, roadmap and agent rules.
  - [ ] 1b. Setup: backend, React app and PostgreSQL run locally, and CI runs
    the tests on every pull request.
  - Demo: start the project and see the React page show a healthy API.

- [ ] **Phase 2: Database**
  - All tables created by migrations, with relationships, seed data and tests.
  - Demo: build an empty database with one command and see the sample data.

- [ ] **Phase 3: Login and roles**
  - Register, log in and log out through the API and simple React pages.
    Protected routes for customer, agent and admin.
  - Demo: log in as each role, and see a customer refused an admin route.

- [ ] **Phase 4: Backend API**
  - Validated and tested endpoints for tickets, comments, articles, tags and
    user management.
  - Demo: create, read, update and delete a ticket through the API, and see
    another customer refused access to it.

- [ ] **Phase 5: React pages**
  - Pages for tickets, comments, articles, tags and user management.
  - Demo: a customer opens a ticket, and an agent answers and resolves it.

- [ ] **Phase 6: n8n**
  - An urgent ticket triggers a Telegram alert. The workflow export is committed.
  - Demo: raise a ticket to Urgent and see the message arrive.

- [ ] **Phase 7: MCP server**
  - Tools to search, create and update tickets, with tests.
  - Demo: use all three tools from Claude Code and see the changes in the app.

- [ ] **Phase 8: Ask feature**
  - Answers from published articles, with links to the sources, and tests.
  - Demo: ask one question the articles answer and one they do not.

- [ ] **Phase 9: Terraform, deployment and CI/CD**
  - Terraform creates the hosting. Every merge to `main` deploys the app and
    checks its health. n8n, MCP and Ask also work live.
  - Demo: merge a small change and see it at the live URL.

- [ ] **Phase 10: README and final checks**
  - README has the live URL, local setup, tests and MCP connection steps. Every
    course requirement is checked on the live app, all CI checks are green, and
    known bugs are fixed.
  - Demo: follow the README from a fresh clone.

## Things the project owner must arrange

- [ ] Add `ibecir` as a collaborator on the GitHub repository (now)
- [ ] Claim the GitHub Student Pack and check its hosting credit (now)
- [ ] Telegram bot and team chat (before Phase 6)
- [ ] Claude API key (before Phase 8)
- [ ] DigitalOcean account and access token (before Phase 9)

## Changing direction

Update this roadmap and the affected spec first, then the code. Record any stack
change in the decision log in `tech-stack.md`.
