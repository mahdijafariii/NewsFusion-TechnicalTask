<p align="center">
  <img src="./assets/banner.svg" width="100%" alt="NewsFusion API" />
</p>

<div align="center">

[![.NET](https://img.shields.io/badge/.NET-Clean_Architecture-512BD4?style=flat&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![ASP.NET Core](https://img.shields.io/badge/ASP.NET_Core-Web_API-512BD4?style=flat)](https://learn.microsoft.com/en-us/aspnet/core/)
[![SQLite](https://img.shields.io/badge/Database-SQLite_(EF_Core)-003B57?style=flat&logo=sqlite&logoColor=white)](https://www.sqlite.org/)
[![Tests](https://img.shields.io/badge/Tests-Unit_%26_Integration-success?style=flat)](#testing)

</div>

**NewsFusion** is a **.NET Clean Architecture** Web API for news and reporter management, built with strict separation of concerns, in-memory caching, Entity Framework Core (SQLite), and comprehensive unit and integration test suites.

---

## Key Features

- **Clean Architecture:** Strict inward dependency flow across Domain, Application, Infrastructure, CrossCutting, and Presentation layers.
- **High-Read Caching:** Uses `InMemoryCache` abstractions in the CrossCutting/Infrastructure layers to reduce database hits under heavy read loads, easily extensible to distributed caches (e.g., Redis).
- **Pluggable Persistence:** Configured with **SQLite** and EF Core migrations out of the box, abstracted behind repository interfaces for straightforward swapping (e.g., PostgreSQL, SQL Server, or Elasticsearch).
- **Automated Testing:** Includes isolated **Unit Tests** for application/business logic and **Integration Tests** using `CustomWebApplicationFactory` with an in-memory SQLite database.

---

## Solution Structure

```text
NewsFusion/
├── NewsFusion.sln
├── NewsFusion.Domain/              # Core entities (Article, Reporter) & repository interfaces
├── NewsFusion.Application/         # Business logic, DTOs, mappers, services & features
├── NewsFusion.Infrastructure/      # EF Core DbContext, migrations, repositories, cache & logger impls
├── NewsFusion.CrossCutting/        # Shared abstractions for caching and logging
├── NewsFusion.Presentation/        # ASP.NET Core Web API controllers, validators & startup
├── NewsFusion.UnitTests/           # Unit tests for application services
└── NewsFusion.IntegrationTests/    # End-to-end API tests via CustomWebApplicationFactory
```

---

## Getting Started

### Prerequisites
- [.NET 7 SDK](https://dotnet.microsoft.com/download) (or later)

### Build & Run

```bash
cd NewsFusion
dotnet restore
dotnet build
dotnet run --project NewsFusion.Presentation
```

### Testing

Run both unit and integration test suites:

```bash
cd NewsFusion
dotnet test
```
