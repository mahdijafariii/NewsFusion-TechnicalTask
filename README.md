# NewsFusion

NewsFusion is a clean-architecture-based .NET application designed for efficient news management, with a focus on scalability, maintainability, and testability.

## Features

- Clean Architecture with clear separation of concerns  
- Cross-Cutting layer for shared abstractions (e.g., Logging, Memory Cache)  
- InMemoryCache for handling high-volume requests efficiently  
- Support for multiple database providers (default: SQLite, extendable to others like Elasticsearch)  
- Unit and Integration Tests for reliability  

## Architecture

The project follows **Clean Architecture** principles, ensuring that dependencies flow inwards.  
- **Application Layer**: Contains business logic and service contracts.  
- **Infrastructure Layer**: Implements persistence (SQLite by default) and external dependencies.  
- **Cross-Cutting Layer**: Provides shared services such as logging and caching abstractions.  
- **Presentation Layer**: ASP.NET Core Web API handling requests and responses.  

This structure allows replacing or upgrading the database, caching strategy, or logging mechanism without impacting the core business logic.

## Database

- **Default**: SQLite (lightweight and file-based, ideal for demo/testing).  
- **Extensible**: Can be replaced with Elasticsearch or any relational database due to abstraction.  

## Caching

High read-load scenarios are optimized using **InMemoryCache** to reduce database hits and provide faster response times.  
The system is also ready for extending with more advanced caching solutions (e.g., Redis).

## Tests

- **Unit Tests**: Cover core application logic.  
- **Integration Tests**: Validate behavior with in-memory SQLite database.  
- Test coverage reports are generated to ensure quality and maintainability.

## Getting Started

### Prerequisites
- .NET 7 SDK (or later)

### Run the Application
```bash
dotnet restore
dotnet build
dotnet run --project NewsFusion.Presentation
