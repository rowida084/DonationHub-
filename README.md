# DonationHub

DonationHub is a donation management REST API built with **ASP.NET Core 10** using **Clean Architecture** principles. It provides authentication, role-based authorization, category management, and a foundation for managing donation-related operations.

## Table of Contents

- [Overview](#overview)
- [Prerequisites](#prerequisites)
- [Project Structure](#project-structure)
- [Getting Started](#getting-started)
  - [1. Clone the Repository](#1-clone-the-repository)
  - [2. Configure User Secrets](#2-configure-user-secrets)
  - [3. Configure the Database](#3-configure-the-database)
  - [4. Apply Database Migrations](#4-apply-database-migrations)
- [Running the Application](#running-the-application)
- [Testing the API](#testing-the-api)
- [Implemented Features](#implemented-features)
- [Design Decisions](#design-decisions)

---

## Overview

DonationHub follows a layered Clean Architecture structure to separate business logic, application use cases, infrastructure concerns, and API endpoints.

The solution uses:

- ASP.NET Core 10 Web API
- Entity Framework Core
- SQL Server
- ASP.NET Core Identity
- JWT Authentication
- Refresh Token Rotation
- Role-Based Authorization
- Scalar for API documentation

## Prerequisites

Make sure the following tools are installed:

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads)
- SQL Server Management Studio (SSMS) — recommended for database inspection.
- Git
- EF Core CLI (`dotnet-ef`)

If EF Core CLI is not installed, install it using:

```bash
dotnet tool install --global dotnet-ef
```

If it is already installed, update it when needed:

```bash
dotnet tool update --global dotnet-ef
```

## Project Structure

The solution consists of four projects with one-way dependencies:

```text
DonationHub/
│
├── Domain/
│   ├── Entities/
│   ├── Enums/
│   └── Common/
│
├── Application/
│   ├── Abstractions/
│   ├── Common/
│   ├── Features/
│   │   ├── Auth/
│   │   └── Categories/
│   └── Options/
│
├── Infrastructure/
│   ├── Data/
│   ├── Identity/
│   ├── Repositories/
│   ├── Configurations/
│   └── Migrations/
│
├── Api/
│   ├── Controllers/
│   ├── OpenApi/
│   └── Program.cs
│
├── DonationHub.sln
└── README.md
```

### Layer Responsibilities

| Project | Responsibility |
|---|---|
| **Domain** | Contains core entities, enums, value objects, and business rules. |
| **Application** | Contains use cases, DTOs, service abstractions, validation, and application logic. |
| **Infrastructure** | Implements database access, repositories, Identity, and other external concerns. |
| **Api** | Exposes REST endpoints, handles HTTP requests, and configures application startup. |

## Getting Started

Follow these steps to run the project locally.

### 1. Clone the Repository

```bash
git clone https://github.com/rowida084/DonationHub-.git
cd DonationHub-
```

Make sure you are in the solution root directory, where `DonationHub.sln` is located.

### 2. Configure User Secrets

Sensitive configuration values are stored using **ASP.NET Core User Secrets** instead of being committed to source control.

Initialize User Secrets for the API project:

```bash
dotnet user-secrets init --project Api
```

#### 2.1 Configure the Seeded Admin

The application seeds an Admin account using the `SeedAdmin` configuration section.

Set the required values:

```bash
dotnet user-secrets set "SeedAdmin:Email" "admin@example.com" --project Api

dotnet user-secrets set "SeedAdmin:Password" "<your-admin-password>" --project Api

dotnet user-secrets set "SeedAdmin:FullName" "System Admin" --project Api
```

Replace the example values with your own credentials.

#### 2.2 Configure Development Test Users

Development test users are seeded when the application runs in the Development environment.

Configure the Campaign Manager:

```bash
dotnet user-secrets set "SeedDevelopmentUsers:CampaignManager:Email" "manager@example.com" --project Api

dotnet user-secrets set "SeedDevelopmentUsers:CampaignManager:Password" "<your-manager-password>" --project Api

dotnet user-secrets set "SeedDevelopmentUsers:CampaignManager:FullName" "Test Campaign Manager" --project Api
```

Configure the Donor:

```bash
dotnet user-secrets set "SeedDevelopmentUsers:Donor:Email" "donor@example.com" --project Api

dotnet user-secrets set "SeedDevelopmentUsers:Donor:Password" "<your-donor-password>" --project Api

dotnet user-secrets set "SeedDevelopmentUsers:Donor:FullName" "Test Donor" --project Api
```

Use passwords that satisfy the application's validation requirements.

#### 2.3 Configure JWT Settings

The application uses JWT access tokens and refresh tokens.

Configure the JWT settings:

```bash
dotnet user-secrets set "Jwt:SecretKey" "<your-secret-key-at-least-32-characters>" --project Api

dotnet user-secrets set "Jwt:Issuer" "DonationHub" --project Api

dotnet user-secrets set "Jwt:Audience" "DonationHubUsers" --project Api

dotnet user-secrets set "Jwt:ExpiryMinutes" "15" --project Api

dotnet user-secrets set "Jwt:RefreshTokenExpiryDays" "7" --project Api
```

The secret key must contain at least 32 characters.

#### 2.4 Configure the Database Connection

The project uses SQL Server with Windows Authentication by default.

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost\\SQLEXPRESS;Database=DonationHubDB;Trusted_Connection=True;TrustServerCertificate=True;" --project Api
```

This connection string assumes:

- SQL Server instance: `localhost\SQLEXPRESS`
- Database name: `DonationHubDB`
- Windows Authentication is enabled.

Adjust the connection string if your SQL Server configuration is different.

> **Security Note:** Never commit real passwords, JWT secret keys, or other sensitive values to the repository. Use User Secrets for local development and secure environment variables or a secrets manager in production.

### 3. Configure the Database

Make sure your SQL Server instance is running.

The application uses the `DefaultConnection` connection string to connect to the `DonationHubDB` database.

The database is created or updated through Entity Framework Core migrations.

### 4. Apply Database Migrations

From the solution root directory, run:

```bash
dotnet ef database update --project Infrastructure --startup-project Api
```

Explanation:

- `--project Infrastructure`: Specifies the project containing the EF Core migrations.
- `--startup-project Api`: Specifies the startup project used to load configuration and dependency injection services.

This command applies the existing migrations to the configured SQL Server database.

## Running the Application

Restore the NuGet packages:

```bash
dotnet restore
```

Run the API:

```bash
dotnet run --project Api
```

The API is configured to run locally using the following URLs:

- HTTPS: `https://localhost:7025`
- HTTP: `http://localhost:5228`

The exact URLs may depend on the configured launch profile.

## Testing the API

### Scalar API Documentation

Scalar provides an interactive interface for exploring and testing the API endpoints.

When running in the Development environment, open:

**https://localhost:7025/scalar**

The OpenAPI document is also available at:

**https://localhost:7025/openapi/v1.json**

### Testing Authentication

1. Open Scalar.
2. Locate the authentication endpoints.
3. Register a new account or use one of the seeded accounts.
4. Call the login endpoint with valid credentials.
5. Copy the returned access token.
6. Use Scalar's authentication/Authorize interface to provide the JWT access token.
7. Call protected endpoints.

### Testing Role-Based Authorization

The application supports the following roles:

- `Admin`
- `CampaignManager`
- `Donor`

Use the seeded Admin credentials to test Admin-only endpoints.

For example:

- Admin can create, update, and delete categories.
- Anonymous users can retrieve categories.
- Authenticated users can access endpoints protected by authentication.
- Admin-only endpoints reject users without the Admin role.

**Note:** A valid JWT token is not sufficient for Admin-only endpoints. The authenticated user must also have the required role.

### Scalar and Swagger

Scalar is the API documentation interface currently configured in the project.

Swagger UI is not currently enabled.

## Implemented Features

The current implementation includes:

### Architecture and Infrastructure

- Clean Architecture with four separate projects.
- Dependency Injection configuration through dedicated service-registration methods.
- Entity Framework Core with SQL Server.
- Fluent API entity configurations.
- Generic Repository and Unit of Work abstractions.
- Soft Delete support and query filters.
- Options validation on application startup.

### Authentication and Authorization

- ASP.NET Core Identity integration.
- User registration and login.
- JWT access token generation.
- Refresh token generation and rotation.
- Refresh token hashing.
- Logout functionality.
- Current authenticated user information.
- Role-based authorization.
- Admin endpoint for creating staff users.
- Seeded Admin and Development test users.

### Category Management

- Admin-only category creation.
- Admin-only category updates.
- Admin-only category deletion.
- Anonymous category listing.
- Anonymous category retrieval by ID.
- Arabic and English category names.
- Optional Arabic and English descriptions.
- Duplicate category name validation.
- Prevention of deleting categories that have associated campaigns.

### API Documentation

- OpenAPI document generation.
- Scalar API documentation interface.
- JWT Bearer security scheme in the OpenAPI document.

## Design Decisions

This section explains important architectural and implementation decisions, including the alternatives considered.

### 1. Clean Architecture

**Decision:** Separate the solution into Domain, Application, Infrastructure, and Api projects.

**Reason:** This separation keeps business rules independent of external technologies and makes the application easier to maintain, test, and extend.

**Alternative:** A single project or a traditional layered project with fewer boundaries.

**Why this alternative was not chosen:** A single project can become difficult to maintain as the application grows, while strict dependency direction helps prevent business logic from depending on infrastructure details.

### 2. Dependency Direction

**Decision:** Dependencies flow inward:

```text
Domain
  ↑
Application
  ↑
Infrastructure
  ↑
Api
```

More precisely:

- Application references Domain.
- Infrastructure references Application and Domain.
- Api references Application and Infrastructure.
- Domain has no dependency on the other projects.

**Reason:** The Domain and Application layers should not depend on implementation details such as databases or HTTP frameworks.

**Alternative:** Allowing all projects to reference each other.

**Why this alternative was not chosen:** That approach creates tight coupling and makes replacing or testing external implementations more difficult.

### 3. Vertical Slice Organization

**Decision:** Organize application functionality by feature, such as `Auth` and `Categories`.

**Reason:** Related use cases, DTOs, and application logic stay close together. This makes features easier to understand and maintain.

**Alternative:** Organizing the entire Application project only by technical type, such as placing all DTOs in one folder and all services in another.

**Why this alternative was not chosen:** As the number of features increases, technical folders can become difficult to navigate because related functionality is spread across multiple locations.

### 4. Generic Repository and Unit of Work for Writes

**Decision:** Use the Generic Repository and Unit of Work abstractions for write operations.

**Reason:** These abstractions centralize persistence operations, separate application logic from EF Core implementation details, and provide a consistent way to manage changes and save them.

**Alternative:** Injecting `DbContext` directly into every service and performing all write operations through it.

**Why this alternative was not chosen:** The repository and Unit of Work abstractions provide a consistent persistence boundary for write operations and reduce direct coupling between application services and EF Core.

### 5. Direct DbContext Access for Reads

**Decision:** Perform read operations directly through `DbContext`, using `AsNoTracking()` and DTO projection, as required by SRS §3.3 rule 5.

**Reason:**

- `AsNoTracking()` avoids unnecessary change-tracking overhead for read-only queries.
- DTO projection retrieves only the fields required by the response.
- Direct queries make filtering, sorting, and selecting specific fields straightforward.
- Read operations do not need the change-management behavior used by write operations.

**Alternative:** Using the Generic Repository for all read and write operations.

**Why this alternative was not chosen:** A generic repository can hide useful EF Core query capabilities and may introduce unnecessary abstractions for read-only queries. Direct read queries are clearer and more efficient for these use cases.

### 6. Entity Framework Core Fluent API

**Decision:** Configure entity mappings and database constraints using Fluent API configurations.

**Reason:** It keeps persistence configuration separate from domain entity definitions and allows database rules to be managed in a centralized, organized way.

**Alternative:** Using data annotations directly on entity classes for all database configuration.

**Why this alternative was not chosen:** Fluent API offers more flexibility for complex relationships, indexes, constraints, and provider-specific configuration without adding persistence concerns to the Domain layer.

### 7. Soft Delete

**Decision:** Use a soft-delete approach for entities that support it, together with query filters.

**Reason:** Soft deletion preserves records instead of permanently removing them, which can be useful for data integrity and future auditing requirements.

**Alternative:** Physically deleting records from the database.

**Why this alternative was not chosen:** Physical deletion permanently removes data and may affect records that still need to be retained or referenced.

### 8. Options Pattern and Configuration Validation

**Decision:** Use strongly typed options classes with validation and startup validation.

**Reason:** This provides a clear structure for application settings and helps detect missing or invalid configuration values early.

**Alternative:** Reading configuration values directly from `IConfiguration` throughout the application.

**Why this alternative was not chosen:** Direct configuration access can spread string-based keys across the codebase and make configuration validation less consistent.

### 9. ASP.NET Core Identity and JWT

**Decision:** Use ASP.NET Core Identity for user and role management, with JWT access tokens and refresh tokens for authentication.

**Reason:** Identity provides established user and role management functionality, while JWT supports stateless authentication for API requests.

**Alternative:** Implementing password storage, user management, and authentication manually, or using cookie-based authentication.

**Why this alternative was not chosen:** Manual authentication introduces unnecessary security risks and implementation complexity. Cookie-based authentication is less suitable for the token-based API authentication flow used by this project.

### 10. Refresh Token Hashing and Rotation

**Decision:** Store hashed refresh tokens and rotate them when they are used.

**Reason:** Hashing prevents the original refresh token from being stored directly in the database. Rotation reduces the usefulness of a refresh token after it has been used.

**Alternative:** Storing refresh tokens as plain text or reusing the same refresh token until expiration.

**Why this alternative was not chosen:** Plain-text storage exposes usable tokens if the database is compromised, while token reuse increases the impact of token theft.

### 11. Scalar and OpenAPI

**Decision:** Use OpenAPI document generation with Scalar as the interactive API documentation interface.

**Reason:** Scalar provides a convenient way to explore endpoints, inspect request and response schemas, and test protected endpoints using Bearer authentication.

**Alternative:** Using Swagger UI or maintaining API documentation manually.

**Why this alternative was not chosen:** Scalar integrates with the generated OpenAPI document and provides an interactive testing experience without maintaining a separate manual API specification.

---

## What Is Included in Sprint 1

The current Sprint 1 implementation establishes the core architecture and API foundation.

It includes:

- Clean Architecture project setup.
- Domain and application foundations.
- Entity Framework Core and SQL Server integration.
- Generic Repository and Unit of Work for write operations.
- Direct, optimized read queries.
- Soft Delete infrastructure.
- Application configuration and options validation.
- ASP.NET Core Identity integration.
- JWT authentication and refresh token handling.
- Role-based authorization.
- Admin staff creation.
- Category management endpoints.
- Database migrations and seed data.
- OpenAPI documentation with Scalar.


##### CQRS Migration with MediatR

### Overview

The application follows the CQRS (Command Query Responsibility Segregation) pattern using MediatR 12.5.0.

Each use case is organized into its own feature slice under `Application/Features`, containing the request, handler, validator, and DTOs when needed.

The controllers are kept thin: they receive HTTP requests, send commands or queries through MediatR, and map the returned results to HTTP responses.

### Feature Organization

Feature slices are organized by module and use case:

```text
Application/
└── Features/
    ├── Auth/
    │   ├── Register/
    │   ├── Login/
    │   ├── RefreshToken/
    │   ├── Logout/
    │   ├── GetCurrentUser/
    │   └── CreateStaff/
    │
    └── Categories/
        ├── CreateCategory/
        ├── GetAllCategories/
        ├── GetCategoryById/
        ├── UpdateCategory/
        └── DeleteCategory/
```

Each command or query has a dedicated handler implementing the corresponding `IRequestHandler<TRequest, TResponse>` interface.

### Read/Write Separation

The application separates write operations from read operations.

**1. Write Operations — Generic Repository and Unit of Work**

Commands that modify application state use the Generic Repository and Unit of Work.

- The Generic Repository handles entity operations such as adding, updating, and removing entities.
- The Unit of Work commits changes to the database through `CompleteAsync()`.
- Business operations remain inside their respective handlers and domain entities.

**Why?**

This keeps persistence operations consistent and separates application business workflows from the underlying data access implementation.

**2. Read Operations — Direct DbContext Access**

Queries can access the database directly through the `IAppDbContext` abstraction.

Read operations use:

- `AsNoTracking()` to avoid unnecessary change tracking.
- `Select()` to project database entities directly into DTOs.
- `ToListAsync()` or `FirstOrDefaultAsync()` to execute the query asynchronously.

**Why?**

Read operations do not need to modify tracked entities or use the Unit of Work. Direct projections retrieve only the required fields, reducing unnecessary data loading and avoiding repository overhead.

The `IAppDbContext` abstraction is defined in the Application layer and implemented by Infrastructure, preserving the Clean Architecture dependency direction.

### Validation

FluentValidation is used to validate incoming commands and queries.

Validators are registered through Application dependency injection and executed automatically by the MediatR validation pipeline behavior.

This keeps input validation separate from handlers and controllers.

### HTTP Response Mapping

Controllers map successful results to appropriate HTTP responses:

| Operation | HTTP Response |
|---|---|
| Create | 201 Created |
| Read | 200 OK |
| Update | 200 OK |
| Delete | 204 No Content |
| Not Found | 404 Not Found |
| Duplicate resource | 409 Conflict |
| Invalid input | 400 Bad Request |

Centralized exception handling and RFC 9457 ProblemDetails are addressed in Task 6.

### Package Version

MediatR is pinned to version `12.5.0` to avoid automatic upgrades to versions requiring a commercial license.

```xml
<PackageReference Include="MediatR" Version="[12.5.0]" />
```

### Task 1 Progress

- Categories CRUD operations migrated to CQRS.
- Identity operations migrated to CQRS: Register, Login, Refresh Token, Logout, Get Current User, and Create Staff.
- Campaign endpoints are scheduled for implementation as part of the Campaigns module.
- Final verification of all Sprint 1 use cases (IDN-01 to IDN-12 and CAT-01 to CAT-04) is still required.
- Read/Write split compliance and request/response type requirements must be reviewed before marking Task 1 complete.


The README will be updated as additional sprint features are implemented.

---

## License

This project is developed as part of a DonationHub software development assignment.
