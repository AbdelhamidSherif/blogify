# Blogify
A modern blog platform where users can create, edit, and manage blog posts easily.

## Overview

Blogify is a minimal blog platform implemented in C# targeting .NET 8. The solution separates responsibilities across layers:

- `Blog.Domain` — Domain entities, value objects, and enums.
- `Blog.Infrastructure` — EF Core DbContext, entity configurations, migrations, and database seed logic.
- `Blog.Application` — Application services and DTOs (business logic boundary).
- `Blog.Console` — Console app used to run seeding and database initialization for local development.

**C# language version:** 12.0  
**Target framework:** .NET 8

## Prerequisites

To get started with Blogify, ensure you have the following installed:

- Visual Studio 2022 (latest updates) or Visual Studio 2022 Developer Command Prompt
- .NET 8 SDK
- SQL Server LocalDB (for the default local connection string)
- EF Core CLI tools (optional): 
  ```sh
  dotnet tool install --global dotnet-ef
  ```

## Default Connection

The default local connection string used by the console app is defined in `Blog.Console/Program.cs`:

```plaintext
Server=(localdb)\\mssqllocaldb;Database=BlogDb;Trusted_Connection=True;TrustServerCertificate=True;
```

For production or CI environments, override the connection string via configuration or environment variables.

## Build and Run

### Using Visual Studio 2022:

1. Open the solution.
2. Set `Blog.Console` as the startup project.
3. Run (F5) to execute the console app. It will create the database (if missing) and run seed logic.

### Using dotnet CLI:
```sh
dotnet build
dotnet run --project Blog.Console
```

## Migrations

Migrations are located in `Blog.Infrastructure/Migrations`.

To apply migrations from the command line (run from the solution folder):

```sh
# Apply migrations using Blog.Console as the startup project so DI/config are available
dotnet ef database update --project Blog.Infrastructure --startup-project Blog.Console
```

To add a migration:

```sh
dotnet ef migrations add <Name> --project Blog.Infrastructure --startup-project Blog.Console
```

## Database Seeding

The console application calls the seed helper at startup (see `Blog.Infrastructure.Seed.SeedData`). Running the console app will attempt to seed and ensure the database is created.

## Project Structure

The project is organized into the following structure:

- `Blog.Domain/Entities` — Contains entities such as `User`, `Post`, `Comment`, `Reaction`, `Follow`, and `BaseEntity`.
- `Blog.Domain/ValueObjects` — Contains value objects like `Email`.
- `Blog.Application/Services` — Service classes for managing users, posts, comments, reactions, and ranking.
- `Blog.Application/DTOs` — Data transfer objects used by services.
- `Blog.Infrastructure/Configurations` — EF entity type configurations.
- `Blog.Infrastructure/Persistence` — Contains `BlogDbContext`.
- `Blog.Infrastructure/Migrations` — EF Core migrations.
- `Blog.Infrastructure/Seed` — Seed logic for populating the database.
- `Blog.Console` — Console host used in development.

## Coding Standards and Contribution

This repository includes an `.editorconfig` and `CONTRIBUTING.md` to define formatting and contribution rules. Please follow those files exactly when creating pull requests (PRs).

## Tests

Currently, no test projects are included. You can add unit or integration tests under a `tests/` directory and configure CI as needed.

## Troubleshooting

- If LocalDB cannot be reached, update the connection string to point to a reachable SQL Server instance.
- If migrations fail, ensure `dotnet-ef` is installed and the startup project is specified correctly.

## License

Add license information here (e.g., MIT) or create a `LICENSE` file.

---

For questions about project conventions, run formats, or contributions, see `CONTRIBUTING.md` and `.editorconfig`.
