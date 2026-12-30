# HelpHub

A simple customer support desk web app for a made-up laptop company.


Status: in development. So far there is one page that shows whether the API and
database are healthy.

## Run it locally

You need Docker, the .NET SDK 10.0.4xx (10.0.405 or later) and Node.js 26.

1. Create your settings file, then set your own `POSTGRES_PASSWORD` in `.env`:

   ```powershell
   Copy-Item .env.example .env
   ```

   Set it before the first start. PostgreSQL keeps the first password it is given.

2. Install the frontend packages and start the database:

   ```powershell
   npm --prefix frontend ci
   docker compose up -d --wait
   ```

3. Start the API, and leave it running:

   ```powershell
   dotnet run --project backend/src/HelpHub.Api
   ```

4. In a second terminal, start the React app:

   ```powershell
   npm --prefix frontend run dev
   ```

5. Open <http://localhost:5173>.

Press Ctrl+C to stop the API and the React app. `docker compose down` stops the
database and keeps its data.

## Run the tests

Docker must be running, because the backend tests start their own PostgreSQL.

```powershell
dotnet test backend
npm --prefix frontend test
```
