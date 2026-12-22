# KaraRestaurant

A multi-layered restaurant management application built with **C# and ASP.NET Core (.NET 8)**.

This repository is presented as a software engineering portfolio sample. It demonstrates practical work on a modular business application, including application layering, data access, authentication, authorization, validation, and REST API development.

## Technology Stack

- C# / .NET 8 / ASP.NET Core
- Entity Framework Core
- Microsoft SQL Server
- Cookie and JWT authentication
- AutoMapper
- FluentValidation
- JavaScript
- AdminLTE

## Solution Structure

| Project | Responsibility |
|---|---|
| `KaraRestaurant` | ASP.NET Core web application, UI, controllers, middleware, and authentication setup |
| `Application` | Application services, DTOs, validation, and use-case logic |
| `Domain` | Domain entities and core business concepts |
| `Restaurant.Infrastructure` | Entity Framework Core persistence, repositories, and database migrations |
| `Restaurant.Framework` | Shared framework components and common utilities |

## Implemented Technical Areas

- Layered architecture with separation of application, domain, and infrastructure concerns
- SQL Server integration using Entity Framework Core
- Repository and application-service patterns
- Cookie and JWT-based authentication
- User, role, and function-based access management
- REST API endpoints and MVC/Razor Pages integration
- Request validation with FluentValidation
- Object mapping with AutoMapper
- Custom Persian date model binding and JSON conversion
- Database schema evolution with EF Core migrations

## Getting Started

### Prerequisites

- .NET 8 SDK
- Microsoft SQL Server
- Visual Studio 2022 or another .NET-compatible IDE

### Configuration

1. Clone the repository:

   ```bash
   git clone https://github.com/pooyamehrabi/KaraRestaurant.git
   ```

2. Open `KaraRestaurant.sln`.
3. Create `KaraRestaurant/appsettings.json` using `KaraRestaurant/appsettings.Example.json` as a template.
4. Set your own database connection string and JWT settings. Do not commit real credentials or secrets.
5. Restore NuGet packages, apply the required EF Core migrations to your database, and run the web project.

The database connection string can also be supplied through the `KaraRestaurantConnectionString` environment variable.

## Portfolio Notes

This is a code sample intended to demonstrate software development experience and technical implementation. It is not presented as a ready-to-deploy production service. Some environment-specific configuration and setup are required before running it.

## Author

**Pooya Mehrabi**  
Senior .NET Developer & IT Specialist

- GitHub: [pooyamehrabi](https://github.com/pooyamehrabi)
- LinkedIn: [Pooya Mehrabi](https://www.linkedin.com/in/pooya-mehrabi)
