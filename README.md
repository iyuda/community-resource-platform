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
| Source Control | Git and GitHub |
| CI/CD | GitHub Actions |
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

Future development:
- Assistance request submission and management.
- Additional organization workflows.
- Deployment to Azure.
- CI/CD automation.

## License

To be determined.