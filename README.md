# KaraRestaurant

**A Multi-Layered Restaurant Management System Built with ASP.NET Core**

KaraRestaurant is a web-based application designed with a layered architecture to support restaurant management operations, business workflows, and extensible application services.

## Technology Stack

- C#
- ASP.NET Core (.NET 8)
- Entity Framework Core
- SQL Server
- ASP.NET Core Identity
- JWT Authentication
- AutoMapper
- FluentValidation
- JavaScript
- AdminLTE

## Project Architecture

The solution is organized into separate layers to improve maintainability, scalability, and separation of concerns.

- **KaraRestaurant** – Web application and presentation layer.
- **Application** – Application services, business workflows, and use cases.
- **Domain** – Core domain entities and business rules.
- **Restaurant.Infrastructure** – Database access and infrastructure implementations.
- **Restaurant.Framework** – Shared framework components and common utilities.

## Key Technical Areas

- Layered application architecture
- Database integration with SQL Server
- Authentication and authorization
- RESTful application endpoints
- Data validation
- Object mapping
- Separation of business logic and infrastructure concerns

## Getting Started

### Prerequisites

- .NET 8 SDK
- Microsoft SQL Server
- Visual Studio 2022 or a compatible IDE

### Installation

1. Clone the repository:

   ```bash
   git clone https://github.com/pooyamehrabi/KaraRestaurant.git
   ```

2. Open `KaraRestaurant.sln` in Visual Studio.

3. Configure your database connection string.

4. Configure the required authentication settings.

5. Restore NuGet packages and build the solution.

6. Run the application.

### Configuration

Create your local configuration file based on:

`KaraRestaurant/appsettings.Example.json`

Set your own database connection string and authentication secrets. Never commit passwords, API keys, or private credentials to source control.

## Project Status

This project is under active development.

## Author

**Pooya Mehrabi**

Senior .NET Developer & IT Specialist

- GitHub: https://github.com/pooyamehrabi
- LinkedIn: https://www.linkedin.com/in/pooya-mehrabi

