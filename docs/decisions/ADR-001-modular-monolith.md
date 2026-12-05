# ADR-001: Use a Modular Monolith

## Status

Accepted

## Context

The Community Resource Platform needs a maintainable backend supporting resource management, organizations, user accounts, and assistance requests.

A microservices architecture would introduce additional infrastructure, deployment, monitoring, and communication complexity.

We want clear separation of responsibilities without unnecessary operational overhead.

## Decision

Use a modular monolith built with ASP.NET Core.

The backend will initially consist of four projects:

- CommunityResource.Api
- CommunityResource.Application
- CommunityResource.Domain
- CommunityResource.Infrastructure

Each project has clearly defined responsibilities and dependencies.

## Alternatives Considered

### Microservices

Advantages:
- Independent deployment.
- Independent scaling.
- Technology flexibility.

Disadvantages:
- More infrastructure.
- Distributed communication.
- Increased operational complexity.

### Traditional Monolithic Application

Advantages:
- Simple deployment.
- Straightforward development.

Disadvantages:
- Can become tightly coupled without architectural boundaries.

## Consequences

Positive:
- Easier local development.
- Simpler deployment.
- Clear separation of concerns.
- Ability to extract services later if justified.

Negative:
- Backend modules share one deployment unit.
- Independent scaling of modules is not initially possible.

## Review Criteria

Reconsider this decision if independent deployment, scaling, or organizational requirements justify introducing separate services.
