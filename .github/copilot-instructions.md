# Copilot Instructions for NewApiProject

<!-- Use this file to provide workspace-specific custom instructions to Copilot. For more details, visit https://code.visualstudio.com/docs/copilot/copilot-customization#_use-a-githubcopilotinstructionsmd-file -->

## Project Overview
This is a modern .NET 8 Web API project built with best practices including:
- Clean Architecture patterns
- Entity Framework Core for data access
- Authentication and authorization
- Comprehensive logging and monitoring
- Health checks and diagnostics
- Swagger/OpenAPI documentation

## Development Guidelines

### Architecture Patterns
- Use Repository pattern for data access
- Implement service layer for business logic
- Use DTOs for API contracts
- Apply SOLID principles
- Implement proper error handling and validation

### Code Style
- Follow C# naming conventions (PascalCase for public members, camelCase for private)
- Use async/await for all I/O operations
- Implement proper exception handling with custom exceptions
- Add comprehensive XML documentation for public APIs
- Use dependency injection throughout the application

### API Design
- Follow RESTful conventions
- Use appropriate HTTP status codes
- Implement proper API versioning
- Add comprehensive input validation
- Use consistent response formats

### Security
- Implement proper authentication and authorization
- Validate all inputs
- Use HTTPS for all endpoints
- Implement rate limiting where appropriate
- Follow OWASP security guidelines

### Testing
- Write unit tests for all business logic
- Implement integration tests for API endpoints
- Use meaningful test names and arrange-act-assert pattern
- Mock external dependencies in unit tests

### Logging and Monitoring
- Use structured logging with appropriate log levels
- Log important business events and errors
- Implement health checks for dependencies
- Add performance monitoring where needed

## Project Structure
- Controllers: API endpoints and request/response handling
- Services: Business logic implementation
- Repositories: Data access layer
- Models: Entity definitions and DTOs
- Infrastructure: Cross-cutting concerns (logging, authentication, etc.)
