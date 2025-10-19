# SimulateMediatR - A Custom MediatR-like Implementation

This project demonstrates how to create a MediatR-like pattern in .NET without using the actual MediatR library. It includes a complete Todo API application with clean architecture.

## Project Structure

The solution follows Clean Architecture principles with the following layers:

- **Domain**: Core entities and interfaces
- **Application**: Business logic, DTOs, Commands, Queries, and Handlers
- **Infrastructure**: Data access, Entity Framework, and repository implementations
- **API**: Web API controllers and startup configuration

## Key Features

### Custom MediatR-like Pattern

The project implements a custom request/response pattern similar to MediatR:

- `IRequest<TResponse>`: Interface for requests that return a response
- `IRequest`: Interface for requests that don't return a response (returns Unit)
- `IRequestHandler<TRequest, TResponse>`: Interface for handling requests
- `IMediator`: Interface for sending requests and getting responses
- `Mediator`: Implementation that uses dependency injection to resolve handlers

### Todo API Endpoints

- `GET /api/todos` - Get all todos
- `GET /api/todos/{id}` - Get todo by ID
- `POST /api/todos` - Create new todo
- `PUT /api/todos/{id}` - Update todo
- `DELETE /api/todos/{id}` - Delete todo

## How to Run

1. Make sure you have .NET 9.0 SDK installed
2. Navigate to the project root directory
3. Restore packages:
   ```bash
   dotnet restore
   ```
4. Run the application:
   ```bash
   dotnet run --project src/SimulateMediatR.API
   ```
5. The API will be available at `https://localhost:7000` (or the port shown in console)
6. Swagger UI will be available at `https://localhost:7000/swagger`

## Architecture Highlights

### Request/Response Pattern

Instead of directly calling services in controllers, the pattern uses:

1. **Commands/Queries**: Represent operations (Create, Read, Update, Delete)
2. **Handlers**: Process these commands/queries using injected dependencies
3. **Mediator**: Routes requests to appropriate handlers

Example:
```csharp
// In Controller
var command = new CreateTodoCommand(title, description);
var result = await _mediator.Send(command);

// Handler processes the command
public class CreateTodoCommandHandler : IRequestHandler<CreateTodoCommand, TodoDto>
{
    public async Task<TodoDto> Handle(CreateTodoCommand request, CancellationToken cancellationToken)
    {
        // Business logic here
    }
}
```

### Dependency Injection Setup

Handlers are registered in `Program.cs`:
```csharp
builder.Services.AddScoped<IRequestHandler<GetAllTodosQuery, IEnumerable<TodoDto>>, GetAllTodosQueryHandler>();
builder.Services.AddScoped<IRequestHandler<CreateTodoCommand, TodoDto>, CreateTodoCommandHandler>();
// ... other handlers
```

### Database

The project uses Entity Framework Core with an in-memory database for demonstration purposes. Sample data is seeded on startup.

## Benefits of This Pattern

1. **Separation of Concerns**: Controllers only handle HTTP concerns, business logic is in handlers
2. **Testability**: Each handler can be tested independently
3. **Maintainability**: Clear separation between commands/queries and their handling logic
4. **Extensibility**: Easy to add cross-cutting concerns like logging, validation, etc.

## Sample Usage

### Create a Todo
```bash
curl -X POST "https://localhost:7000/api/todos" \
     -H "Content-Type: application/json" \
     -d '{"title": "Learn MediatR Pattern", "description": "Understand the custom implementation"}'
```

### Get All Todos
```bash
curl -X GET "https://localhost:7000/api/todos"
```

This implementation provides a solid foundation for understanding how MediatR works internally and how you can create similar patterns in your applications.
