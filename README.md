# ImmoSpace
A multi-tenant real estate management SaaS platform designed to help real estate agencies manage their properties, clients, transactions, and daily operations.

## Tech Stack

- **Backend:** ASP.NET Core Web API (.NET)
- **Architecture:** Clean Architecture
- **Database:** SQL Server / PostgreSQL (to be finalized)
- **ORM:** Entity Framework Core
- **API Documentation:** Swagger / OpenAPI

## Project Structure

```
ImmoSpace/
├── ImmoSpace.Api/             # HTTP endpoints and presentation layer
├── ImmoSpace.Domain/          # Core business entities and rules
├── ImmoSpace.Application/     # Use cases and application logic
├── ImmoSpace.Infrastructure/  # Database and external services
└── ImmoSpace.sln
```

## Prerequisites

- .NET SDK
- Git
- IDE (Visual Studio, Rider, or VS Code)

## Getting Started

### 1. Clone the repository

```
git clone <repository-url>
cd ImmoSpace
```

### 2. Restore dependencies

```
dotnet restore
```

### 3. Build the solution

```
dotnet build
```

### 4. Run the API

```
dotnet run --project ImmoSpace.Api
```

### 5. Explore API documentation
When running in Development mode, access Swagger UI at:

```
https://localhost:<port>/swagger
```
Replace `<port>` with the port displayed in the terminal.

## Environments
The API supports:

- **Development:** Local development and debugging.
- **Production:** Production deployment configuration.
Environment-specific settings are managed through `appsettings` files and environment variables.

## License
To be defined.
