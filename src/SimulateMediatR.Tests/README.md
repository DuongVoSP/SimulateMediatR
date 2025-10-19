# SimulateMediatR Tests

This project contains comprehensive unit and integration tests for the SimulateMediatR application.

## Test Structure

### Unit Tests (`Unit/`)
- **Common/**: Tests for core infrastructure like Mediator and Unit
- **Todos/Commands/**: Tests for command handlers (Create, Update, Delete)
- **Todos/Queries/**: Tests for query handlers (GetAll, GetById)

### Integration Tests (`Integration/`)
- **API/**: HTTP API endpoint tests using `WebApplicationFactory`
- **Application/**: End-to-end tests for the Mediator pattern
- **Infrastructure/**: Database and repository integration tests
- **Database/**: Entity Framework and database operation tests

## Test Categories

### 1. Unit Tests
Test individual components in isolation using mocks:
- Handler logic validation
- Mediator request/response handling
- Unit struct behavior
- Repository contract validation

### 2. Integration Tests
Test component interactions with real dependencies:
- Database operations with Entity Framework
- API endpoints with HTTP requests
- Mediator pattern end-to-end workflows
- Repository implementations with database

## Running Tests

### Run All Tests
```bash
dotnet test
```

### Run Specific Test Categories
```bash
# Unit tests only
dotnet test --filter Category=Unit

# Integration tests only
dotnet test --filter Category=Integration

# Specific test class
dotnet test --filter FullyQualifiedName~MediatorTests
```

### Run with Coverage
```bash
dotnet test --collect:"XPlat Code Coverage"
```

## Test Features

- **Moq**: For mocking dependencies in unit tests
- **FluentAssertions**: For readable test assertions
- **AutoFixture**: For generating test data
- **xUnit**: Test framework
- **In-Memory Database**: For integration tests without external dependencies

## Test Data Management

- Uses `TestFixtures` helper class for creating test data
- Each integration test uses isolated database instances
- Seeded data for consistent API testing

## Key Test Scenarios

1. **Mediator Pattern**: Validates custom MediatR-like implementation
2. **CRUD Operations**: Tests all Todo operations through handlers
3. **API Endpoints**: HTTP request/response validation
4. **Database Operations**: Entity Framework integration
5. **Error Handling**: Exception scenarios and edge cases
6. **End-to-End Workflows**: Complete user journeys
