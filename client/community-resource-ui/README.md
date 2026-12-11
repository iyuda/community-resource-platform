# Community Resource Platform — Angular UI

The Angular frontend for the Community Resource Platform, a web application for discovering and managing community resources and organizations.

## Technology

- Angular 19
- TypeScript
- Angular Router
- Reactive Forms
- SCSS
- Jasmine and Karma

## Prerequisites

- Node.js and npm
- Angular application dependencies installed
- Community Resource Platform API running locally

## Getting Started

From this directory:

```bash
npm install
```

Start the development server:

```bash
npm start -- --configuration development
```

Open:

```text
http://localhost:4200
```

The development proxy forwards `/api` requests to the local ASP.NET Core API at `https://localhost:7180`.

Make sure the backend API is running before using the application.

## Available Features

### Organizations
- Browse organizations
- View organization details
- Create and edit organizations
- Deactivate organizations

### Resources
- Browse community resources
- Search and filter resources
- Filter by category and location
- Navigate paginated results
- View resource details
- Create and edit resources
- Deactivate resources

## Build

Create a production build:

```bash
npm run build
```

## Tests

Run unit tests:

```bash
npm test
```

## Project Structure

```text
src/
  app/
    core/             # Shared models and API services
    features/
      organizations/  # Organization pages and components
      resources/      # Resource pages and components
    shared/           # Shared UI components
  environments/       # Environment configuration
