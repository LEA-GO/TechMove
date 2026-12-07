# TechMove Global Logistics Management System (GLMS)

GLMS is a logistics management platform for the fictional company **TechMove Logistics**, built with ASP.NET Core on .NET 10. It manages clients, freight contracts and the service requests raised against those contracts. It also supports uploading signed-agreement PDFs, role-based access for Admin and Manager users, and live USD-to-ZAR currency conversion through an external exchange-rate API.

The solution uses a **service-oriented architecture**. A Web API owns the database and the business rules, and an MVC frontend talks to it only over HTTP with JWT bearer authentication. Unit and integration tests cover both layers, and Docker Compose runs the whole stack.

## Highlights

- **Clear separation of concerns:** a layered API (Controller → Service → Repository → EF Core), with a frontend that has no direct database access.
- **Design patterns where they earn their place:**
  - a **Builder** constructs and validates contracts;
  - a **Factory** applies the service-request workflow rules;
  - a **Strategy** makes the currency-conversion provider pluggable.
- **Security:** JWT authentication between the frontend and the API, role-based authorisation, and secrets read from environment variables instead of being committed.
- **Integrations:** live exchange rates from `open.er-api.com` behind the Strategy interface, and PDF uploads stored in a named Docker volume.
- **Tested:** 15 unit tests and 13 integration tests. The integration tests host the API in process with `WebApplicationFactory` and an in-memory database.
- **Containerised:** multi-stage Docker builds and a Compose file that waits for SQL Server to be healthy and applies EF Core migrations on start-up.

## Solution Structure

| Project | Type | Responsibility |
| --- | --- | --- |
| `TechMove.GLMS.Shared` | Class library | Domain models, enums and DTOs: the shared contract between the API and the frontend |
| `TechMove.GLMS.Api` | ASP.NET Core Web API | Owns the SQL Server database, the business rules and the REST endpoints; issues and validates JWTs |
| `TechMove.GLMS.Web` | ASP.NET Core MVC | The browser-facing frontend, a pure HTTP client of the API |
| `TechMove.GLMS.Tests` | xUnit | Unit and integration tests (28 in total) |

## Tech Stack

C# · ASP.NET Core 10 (Web API and MVC) · Entity Framework Core · SQL Server · JWT · Swagger/OpenAPI · xUnit, Moq and FluentAssertions · Docker and Docker Compose

## Getting Started

### With Docker (recommended)

```bash
docker compose up --build
```

When the containers report healthy:

| Service | URL |
| --- | --- |
| Frontend (MVC) | <http://localhost:5090> |
| API (Swagger UI) | <http://localhost:5080/swagger> |

Compose ships with development defaults. To set your own SQL Server password and JWT signing key, create a `.env` file next to `docker-compose.yml`. Git already ignores it.

```env
SQL_SA_PASSWORD=Your_Strong_Password_Here
JWT_SECRET=A_Long_Random_Secret_At_Least_32_Characters_Long
```

Stop everything with `docker compose down`.

### Without Docker

You need the .NET 10 SDK and a local SQL Server. Point the connection string in `TechMove.GLMS.Api/appsettings.json` at your server, then run each project in its own terminal:

```bash
dotnet run --project TechMove.GLMS.Api
dotnet run --project TechMove.GLMS.Web
```

### Demo accounts

The API seeds two in-memory accounts for local use:

| Role | Username | Password |
| --- | --- | --- |
| Admin | `admin` | `Admin@123` |
| Manager | `manager` | `Manager@123` |

## Running the Tests

```bash
dotnet test TechMove.GLMS.Tests
```

The tests need no SQL Server: the integration tests use an in-memory database.

## Author

Designed and built by Leago Tema.
