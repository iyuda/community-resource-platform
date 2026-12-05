# System Architecture

## 1. Overview

The Community Resource Platform uses a layered architecture with a separate Angular frontend and ASP.NET Core backend.

## 2. Technology Stack

| Component | Technology |
|---|---|
| Backend | ASP.NET Core Web API |
| Frontend | Angular |
| Language | C# / TypeScript |
| Database | SQL Server |
| ORM | Entity Framework Core |
| API Documentation | OpenAPI / Swagger |
| Authentication | ASP.NET Core Identity |
| Source Control | Git / GitHub |
| CI/CD | GitHub Actions |
| Cloud | Microsoft Azure |

## 3. High-Level Architecture

    Angular Application
           |
           | HTTPS / REST / JSON
           v
    ASP.NET Core API
           |
           v
    Application Layer
           |
           v
    Domain Layer
           |
           v
    Infrastructure Layer
           |
           v
       SQL Server

## 4. Backend Projects

### CommunityResource.Api

Responsibilities:
- HTTP endpoints.
- Request and response handling.
- Authentication and authorization configuration.
- Dependency injection configuration.
- API documentation.

### CommunityResource.Application

Responsibilities:
- Application use cases.
- Business workflows.
- Input validation.
- Interfaces for infrastructure services.

### CommunityResource.Domain

Responsibilities:
- Core business entities.
- Domain rules.
- Enumerations and value objects.
- Domain-level abstractions.

Dependencies: none on other application projects.

### CommunityResource.Infrastructure

Responsibilities:
- Entity Framework Core.
- SQL Server persistence.
- Repository implementations where needed.
- External service integrations.

## 5. Frontend

CommunityResource.Web will contain the Angular application.

Responsibilities:
- Resource directory and search.
- Organization profiles.
- User registration and authentication interfaces.
- Assistance request workflows.
- Administrative interfaces.

## 6. Dependency Rules

- Domain must not depend on other application layers.
- Application may depend on Domain.
- Infrastructure may depend on Application and Domain.
- API is the composition root and may reference Application and Infrastructure.
- Frontend communicates with the API through HTTP.

## 7. Database Strategy

- SQL Server is the primary relational database.
- Entity Framework Core manages persistence.
- Migrations are used for schema changes.
- Database credentials must never be committed to source control.

## 8. API Design

- Use REST conventions.
- Exchange data using JSON.
- Use appropriate HTTP status codes.
- Validate incoming requests.
- Support pagination for resource searches.
- Document endpoints using OpenAPI.

## 9. Security

- Use authenticated access for private operations.
- Apply role-based authorization.
- Validate permissions on the server.
- Protect user and organization data.
- Store secrets outside source control.
- Use HTTPS in deployed environments.

## 10. Testing Strategy

- Unit tests for application and domain behavior.
- Integration tests for API and database interactions.
- Frontend tests for Angular components and services.
- Automated build and test execution through GitHub Actions.

## 11. Deployment Strategy

Development will initially take place locally.

Azure deployment will be considered after verifying free-tier eligibility, quotas, and potential costs.

## 12. Architectural Evolution

Architecture decisions will be documented in docs/decisions.

The system will initially use a modular monolithic backend rather than microservices to reduce operational complexity.
