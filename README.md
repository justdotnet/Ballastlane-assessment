# Ballast Lane Engineering Assignment

This is my submission for the Ballast Lane backend/fullstack assignment. I'll try to explain what I built and the decisions I made as I went.

---

## What I built

A task management app with a .NET backend and a React frontend. Users can register, log in, and manage their own tasks (create, update, delete, filter by status). Nothing fancy on the UI side, the main focus was on the backend architecture.

---

## Thought process

### Starting point

The requirement said "clean architecture" so the first thing I did was think about how to slice the solution. I went with the classic four-layer split:

- **Domain** — entities and repository interfaces, no dependencies on anything
- **Application** — services that hold the business logic, depends only on Domain
- **Infrastructure** — the actual database stuff (Npgsql, raw SQL), implements the interfaces
- **API** — controllers, DI wiring, JWT config

The point of this split is that if you want to swap the database, or run tests without hitting a real DB, you can do it without touching business logic. Which leads me to...

### Database abstraction

I initially wrote everything directly against Npgsql, which worked fine but meant switching to SQL Server would require modifying existing code — not great from an OCP standpoint.

So I refactored to use `System.Data.Common` abstract base classes (`DbConnection`, `DbCommand`, `DbDataReader`) throughout the repositories. Then I introduced two interfaces:

- `IDbConnectionFactory` — each provider (Postgres, SQL Server) implements this and returns its own connection type
- `ISqlDialect` — holds the SQL strings that differ between providers. Postgres uses `RETURNING` to get the row back after insert/update, SQL Server uses `OUTPUT INSERTED.*`. Stuff like that.

Now to switch databases you just change two lines in `appsettings.json`:

```json
"DatabaseProvider": "SqlServer",
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Database=ballastlane_db;Trusted_Connection=True;"
}
```

No code changes. I thought this was a cleaner solution than just "swap Npgsql for SqlClient and update the queries".

### Why raw SQL and not EF or Dapper

The requirements said not to use ORMs or micro-ORMs, so I went with raw ADO.NET. It's more verbose but honestly gives you full control. The dialect approach above is basically doing what Dapper would do for you automatically, but manually.

### Auth

JWT with BCrypt for passwords. Pretty standard. The token carries the user's id as the `sub` claim and the controllers pull it out from there to enforce that users can only see/edit their own tasks.

### Testing

I wrote unit tests for the service layer using Moq to mock the repositories. 15 tests total covering things like:
- you can't update someone else's task
- title is required
- registration fails if email is already taken
- login returns a JWT on success

Didn't write integration tests against a real DB — that would need a test container setup which felt outside scope.

### Frontend

React + Vite, nothing fancy. Three pages: login, register, tasks. The tasks page has filter tabs (all / pending / in-progress / completed) and a modal for creating/editing. State is minimal — just React context for the logged in user.

---

## How to run it

### Prerequisites

- .NET 10 SDK
- Node 18+
- PostgreSQL running locally (or change the config to point at SQL Server)

### Backend

```bash
# from repo root
cd BallastLaneAssignment
dotnet run
```

The app will create the tables and seed a demo user on first startup.

Demo credentials: `demo@example.com` / `Demo1234!`

API runs on `http://localhost:5299`

### Frontend

```bash
cd frontend
npm install
npm run dev
```

Frontend runs on `http://localhost:5173`

### Running tests

```bash
cd BallastLaneAssignment.Tests
dotnet test
```

---

## Project structure

```
BallastLaneAssignment.Domain/          # Entities, repository interfaces
BallastLaneAssignment.Application/     # Services, application interfaces
BallastLaneAssignment.Infrastructure/  # Repositories, DB factories, SQL dialects
BallastLaneAssignment/                 # ASP.NET Web API (controllers, Program.cs)
BallastLaneAssignment.Tests/           # xUnit unit tests
frontend/                              # React + Vite app
```

---

## If I had more time

A few things I would have done differently or added:

- Proper migration system instead of the `DatabaseInitializer` approach (Flyway or just versioned SQL scripts)
- Refresh tokens — right now the JWT just expires and the user gets logged out
- Integration tests using Testcontainers to spin up a real Postgres instance
- The frontend could use proper form validation and better error messages
- Pagination on the tasks endpoint, it returns everything right now

## Notes

The `DatabaseProvider` config key is the switch for choosing between PostgreSQL and SQL Server. Both providers are wired up and ready to go, just need a valid connection string for whichever you pick.
