# Community Resource Platform

A web platform that helps people discover community resources and connect with organizations offering assistance.

## Project Goals

- Help people find local community resources.
- Allow organizations to publish and maintain resource listings.
- Provide search and filtering by resource category and location.
- Allow people to submit assistance requests.
- Give organizations tools to manage their listings and requests.

## Technology Stack

| Area | Technology |
|---|---|
| Backend | C#, ASP.NET Core Web API (.NET 10) |
| Frontend | Angular 19 |
| Database | SQL Server |
| ORM | Entity Framework Core |
| Validation | FluentValidation |
| API | ASP.NET Core Minimal APIs |
| Testing | xUnit |
| Containers | Docker, Docker Compose |
| Web Server | Nginx |
| Source Control | Git and GitHub |
| CI/CD | GitHub Actions (planned) |
| Cloud | Microsoft Azure (planned) |

## Architecture

The application follows a layered backend architecture and uses a separate Angular frontend.

```text
community-resource-platform/
├── client/
│   └── community-resource-ui/       # Angular application
├── server/
│   ├── CommunityResource.Api/       # HTTP endpoints
│   ├── CommunityResource.Application/ # Application services and DTOs
│   ├── CommunityResource.Domain/    # Entities and business rules
│   └── CommunityResource.Infrastructure/ # EF Core and persistence
├── tests/
├── docs/
├── codegen/
├── docker-compose.yml
└── CommunityResourcePlatform.slnx
```

### Backend Layers

- **Domain** – Core business entities, enums, and business rules.
- **Application** – Application services, DTOs, validation, and repository interfaces.
- **Infrastructure** – SQL Server persistence, EF Core configurations, repositories, migrations, and development data seeding.
- **API** – ASP.NET Core Minimal API endpoints, dependency injection, and HTTP error handling.

### Frontend

The Angular application is a standalone frontend located in `client/community-resource-ui`.

It communicates with the backend through HTTP API services.

### Docker Architecture

Docker Compose runs the application as three services:

- **Frontend** – Angular application built and served by Nginx.
- **API** – ASP.NET Core Web API.
- **Database** – SQL Server 2022.

Nginx serves the frontend and forwards `/api` requests to the API container. SQL Server data is stored in a persistent Docker volume.

## Implemented Features

### Organizations

- Create, view, update, and deactivate organizations.
- Organization details and contact information.
- Active organization directory.

### Resources

- Create, view, update, and deactivate resources.
- Resource categories and organization associations.
- Search by keyword.
- Filter by category, city, and state.
- Paginated resource listings.

### Backend

- Entity Framework Core with SQL Server.
- Database migrations.
- FluentValidation request validation.
- Consistent API error responses using Problem Details.
- Development-only sample data seeding.

### Frontend

- Angular resource directory.
- Organization directory.
- Resource and organization forms and detail views.
- Responsive layouts for desktop and mobile.

## Getting Started

There are two ways to run the application:

1. Docker Compose – Runs the frontend, API, and SQL Server together.
2. Local development – Runs the API and Angular frontend separately.

## Option 1: Run with Docker Compose

### Prerequisites

- Docker Desktop with the Docker Compose plugin.
- Git.

### 1. Clone the Repository

```powershell
git clone https://github.com/iyuda/community-resource-platform.git
cd community-resource-platform
```

### 2. Configure the Database Password

Create a `.env` file in the repository root.

Add a SQL Server administrator password:

```dotenv
MSSQL_SA_PASSWORD=ReplaceWithYourStrongPassword123!
```

Use a strong password that meets SQL Server password complexity requirements.

The `.env` file contains local credentials and must not be committed to source control.

### 3. Build and Start the Application

From the repository root:

```powershell
docker compose up -d --build
```

Docker Compose builds the frontend and API images, starts SQL Server, waits for the database health check, and starts the API and frontend.

The API applies database migrations on startup. Development data seeding is enabled in the Docker Compose configuration.

### 4. Open the Application

| Component | URL |
|---|---|
| Angular frontend | http://localhost:4200 |
| ASP.NET Core API | http://localhost:8080 |
| API health check | http://localhost:8080/health |

The frontend communicates with the API through the Nginx reverse proxy.

### 5. View Container Status and Logs

Check running containers:

```powershell
docker compose ps
```

View application logs:

```powershell
docker compose logs -f
```

View API logs only:

```powershell
docker compose logs api
```

### 6. Stop the Application

```powershell
docker compose down
```

This stops and removes the containers but preserves the SQL Server database volume.

To remove the database volume and its data as well:

```powershell
docker compose down -v
```

**Warning:** The second command permanently removes the database data stored in the Docker volume.

## Option 2: Run Locally for Development

### Prerequisites

Install the following:

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [Node.js](https://nodejs.org/)
- SQL Server or SQL Server LocalDB
- Git

### 1. Clone the Repository

```powershell
git clone https://github.com/iyuda/community-resource-platform.git
cd community-resource-platform
```

Check out the development branch:

```powershell
git checkout feature/backend-foundation
```

### 2. Configure the Database

Configure the `DefaultConnection` connection string in the API project's development configuration:

`server/CommunityResource.Api/appsettings.Development.json`

Use a connection string appropriate for your local SQL Server installation.

Do not commit local credentials or sensitive connection information.

### 3. Apply Database Migrations

From the repository root:

```powershell
dotnet tool install --global dotnet-ef
dotnet ef database update --project server/CommunityResource.Infrastructure --startup-project server/CommunityResource.Api
```

If the EF Core tool is already installed, update it as appropriate rather than installing it again.

### 4. Optional: Load Development Sample Data

The project includes sample Brooklyn organizations and resources.

Seeding is disabled by default and requires both the Development environment and an explicit configuration setting.

See [Development Data Seeding](docs/development-data-seeding.md) for instructions.

### 5. Start the Backend

From the repository root:

```powershell
dotnet run --project server/CommunityResource.Api
```

The development API uses:

- HTTPS: `https://localhost:7180`
- HTTP: `http://localhost:5227`

### 6. Start the Angular Frontend

Open a second terminal:

```powershell
cd client/community-resource-ui
npm install
npx ng serve --configuration development
```

Open the application:

`http://localhost:4200`

The development Angular proxy forwards `/api` requests to the backend.

## Running Tests

From the repository root:

```powershell
dotnet test CommunityResourcePlatform.slnx
```

To build the Angular application:

```powershell
cd client/community-resource-ui
npm install
npx ng build
```

## Development Approach

The project is developed incrementally using:

- Agile-style development and GitHub Issues.
- Feature branches and pull requests.
- Automated unit and integration tests.
- Documented architectural decisions.
- Containerized local development.
- Continuous integration and deployment as the project evolves.

## Project Status

The initial application foundation is implemented.

Completed:

- Backend architecture and persistence.
- Organization management.
- Resource management and search.
- API validation and error handling.
- Angular frontend.
- Responsive UI.
- Development sample data seeding.
- Automated tests.
- Dockerfiles for the API and frontend.
- Docker Compose configuration for the full application stack.
- Nginx frontend hosting and API reverse proxy.

Future development:

- Assistance request submission and management.
- Additional organization workflows.
- GitHub Actions CI/CD automation.
- Deployment to Azure.

## License

To be determined.