# Blogify
A modern blog platform where users can create, edit, and manage blog posts efficiently.

## Overview

**Blogify** is a minimal blog platform implemented in **C#** targeting **.NET 8**, designed with **Onion Architecture** principles. The solution cleanly separates responsibilities into four projects:

- **`Blog.Domain`** — Contains **entities** (e.g., `User`, `Post`, `Comment`) and **Value Objects** (e.g., `Email`) that encapsulate domain rules and ensure data consistency.
- **`Blog.Application`** — Application layer with **services** and **DTOs**, serving as the boundary for business logic.
- **`Blog.Infrastructure`** — Implements database interactions using **EF Core Code-First Approach**, including `DbContext`, entity configurations, migrations, and seeding.
- **`Blog.Console`** — Console host used to run database seeding and initialization during development.

**C# language version:** 12.0  
**Target framework:** .NET 8

### About Value Objects

Value Objects represent concepts in the domain that have **no identity** but are defined by their **attributes** and **behavior**. For example, an `Email` value object ensures a valid email format and encapsulates equality logic. Using Value Objects improves **domain integrity** and prevents scattered validation logic.

---

## Project Structure

- **Domain Layer (`Blog.Domain`)**
  - `Entities` — Core domain entities like `User`, `Post`, `Comment`, `Reaction`, and `Follow`.
  - `ValueObjects` — Immutable types enforcing business rules, e.g., `Email`.

- **Application Layer (`Blog.Application`)**
  - `Services` — Contains classes for managing users, posts, comments, reactions, and ranking.
  - `DTOs` — Data Transfer Objects for passing data between layers.

- **Infrastructure Layer (`Blog.Infrastructure`)**
  - `Configurations` — EF Core entity type configurations.
  - `Persistence` — Contains `BlogDbContext` (Code-First).
  - `Migrations` — Database migrations created with Code-First approach.
  - `Seed` — Database seeding logic.

- **Console Layer (`Blog.Console`)**
  - Entry point for development tasks like database creation and seeding.

---

## Diagram: Onion Architecture

![Blogify Onion Architecture](./blogify_onion_architecture.png)

*Diagram showing the four layers: Domain (Entities, ValueObjects), Application (DTOs, Services), Infrastructure (Migrations, Configurations, Seeding), Console (Database initialization and seeding). Outer layers depend on inner layers.*

---

## Prerequisites

- Visual Studio 2022 (latest updates) or VS Developer Command Prompt
- .NET 8 SDK
- SQL Server LocalDB (default local connection)
- EF Core CLI tools (optional):

```sh
dotnet tool install --global dotnet-ef
```

### Default Connection

The default connection string (used by `Blog.Console`) is:

```
Server=(localdb)\mssqllocaldb;Database=BlogDb;Trusted_Connection=True;TrustServerCertificate=True;
```

For production, override via configuration or environment variables.

---

## Build and Run

### Using Visual Studio

1. Open the solution.
2. Set `Blog.Console` as the startup project.
3. Run (F5) to initialize the database and seed data.

### Using dotnet CLI

```sh
dotnet build
dotnet run --project Blog.Console
```

---

## Migrations

Located in `Blog.Infrastructure/Migrations`.  
This project uses **Code-First Approach**, so the database schema is generated from your C# classes.

**Apply migrations:**

```sh
dotnet ef database update --project Blog.Infrastructure --startup-project Blog.Console
```

**Add a migration:**

```sh
dotnet ef migrations add <Name> --project Blog.Infrastructure --startup-project Blog.Console
```

---

## Database Seeding

The console app calls `SeedData` at startup. Running `Blog.Console` will create the database if missing and seed initial data.

---

## Contribution & Coding Standards

Follow the `.editorconfig` and `CONTRIBUTING.md` rules when making changes or submitting PRs.

---

## Tests

No test projects are included yet. You can add unit or integration tests under a `tests/` folder and configure CI as needed.

---

## Troubleshooting

- Update the connection string if LocalDB is unreachable.
- Ensure `dotnet-ef` is installed and the startup project is correctly specified if migrations fail.
