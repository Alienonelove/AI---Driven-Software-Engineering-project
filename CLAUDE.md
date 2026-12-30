# Agent Rules

HelpHub is a customer support desk web app, built with spec-driven development.

## Read first

Before any work, read:

- `specs/mission.md`: what we build and what is out of scope
- `specs/tech-stack.md`: the fixed stack and the rules for every layer
- `specs/roadmap.md`: the phases and the current status
- the current phase's folder in `specs/`

If a request conflicts with these files, say so and ask before continuing.

## Workflow for every phase

1. **Branch.** Confirm the previous phase is merged. Update `main`, then create
   `feature/phase-<N>-<short-name>`.
2. **Specify.** Ask the user about anything unclear. Then write three files in
   `specs/YYYY-MM-DD-<feature-name>/`, dated the day the spec is created:
   - `requirements.md`: what the phase must do, and what it leaves out
   - `plan.md`: small, numbered task groups, in order
   - `validation.md`: the checks that prove the phase is done, including tests
     and the demo from the roadmap

   Show them to the user. Commit them after approval, before writing any code.
3. **Build.** Do one task group at a time, with its tests. Run the tests, show
   the result, and make one local commit. Then start the next group.
4. **Validate.** The user runs the checks in `validation.md`, pushes the branch
   and opens the pull request. Give the user the commands and a suggested PR
   title and description.
5. **Update.** Once the user confirms the checks pass, update the roadmap and
   any spec that no longer matches the code. Commit this locally on the same
   branch. The user pushes it before the merge, so each phase stays in its own
   pull request.

The constitution pull request (Phase 1a) is the only one without these three
files. It also keeps its original branch name, `phase-1-constitution`. The branch and
folder names above apply to every phase from 1b on.

## Code folders

- `backend/`: the ASP.NET Core API, the MCP server and their tests
- `frontend/`: the React app
- `infra/`: Terraform and deployment files

## Git

- Never run `git push` or open a pull request. Only commit locally. The user
  tests, pushes, and opens and merges pull requests.
- Never commit directly to `main`. The first commit, with the README and
  `.gitignore`, was the only exception.
- Never combine two phases in one branch or pull request.
- Keep commits small, with a short message that says what changed.
- Do not rewrite pushed history.

## Code

- Build only what the current phase's requirements ask for.
- Prefer simple, readable code that a student can explain.
- Do not add a library or change the stack without a recorded decision or an
  approved plan, as `tech-stack.md` describes.
- Never delete, skip or weaken a test to make it pass.
- Report failures honestly. Do not say something works unless you ran it.

## Secrets

- Never commit an API key, password, token or connection string.
- Never ask the user to paste a secret into the chat. Tell them which variable
  to set in `.env` or GitHub Actions secrets.
- Do not open or print `.env`. Use `.env.example` to see which variables exist.
- Check the staged changes for secrets before every commit.

## Commands

Run these from the repository root, with Docker running. First-time setup is in
`README.md`.

- Start the database: `docker compose up -d --wait`
- Start the API: `dotnet run --project backend/src/HelpHub.Api`
  (`http://localhost:5080`)
- Start the React app: `npm --prefix frontend run dev` (`http://localhost:5173`)
- Backend tests: `dotnet test backend`
- Frontend tests: `npm --prefix frontend test`
- Frontend type-check and build: `npm --prefix frontend run build`
- Stop the API or React app: Ctrl+C
- Stop the database and keep its data: `docker compose down`
