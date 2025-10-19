using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SimulateMediatR.Application.Common;
using SimulateMediatR.Application.Common.Interfaces;
using SimulateMediatR.Application.Todos.Commands;
using SimulateMediatR.Application.Todos.Models;
using SimulateMediatR.Application.Todos.Queries;
using SimulateMediatR.Infrastructure.Data;
using Xunit;

namespace SimulateMediatR.Tests.Integration.Application;

public class MediatorIntegrationTests : IDisposable
{
    private readonly ServiceProvider _serviceProvider;
    private readonly IMediator _mediator;
    private readonly TodoDbContext _context;

    public MediatorIntegrationTests()
    {
        var services = new ServiceCollection();

        // Add in-memory database
        services.AddDbContext<TodoDbContext>(options =>
            options.UseInMemoryDatabase("MediatorTestDb_" + Guid.NewGuid().ToString()));

        // Add Infrastructure
        services.AddScoped<Domain.Interfaces.ITodoRepository, Infrastructure.Repositories.TodoRepository>();

        // Add Mediator
        services.AddScoped<IMediator, Mediator>();

        // Add Handlers
        services.AddScoped<IRequestHandler<GetAllTodosQuery, IEnumerable<TodoDto>>, Application.Todos.Queries.GetAllTodosQueryHandler>();
        services.AddScoped<IRequestHandler<GetTodoByIdQuery, TodoDto?>, Application.Todos.Queries.GetTodoByIdQueryHandler>();
        services.AddScoped<IRequestHandler<CreateTodoCommand, TodoDto>, Application.Todos.Commands.CreateTodoCommandHandler>();
        services.AddScoped<IRequestHandler<UpdateTodoCommand, TodoDto>, Application.Todos.Commands.UpdateTodoCommandHandler>();
        services.AddScoped<IRequestHandler<DeleteTodoCommand, Unit>, Application.Todos.Commands.DeleteTodoCommandHandler>();

        _serviceProvider = services.BuildServiceProvider();
        _mediator = _serviceProvider.GetRequiredService<IMediator>();
        _context = _serviceProvider.GetRequiredService<TodoDbContext>();
        
        _context.Database.EnsureCreated();
    }

    [Fact]
    public async Task Mediator_ShouldHandleCreateTodoCommand_Successfully()
    {
        // Arrange
        var command = new CreateTodoCommand("Test Todo", "Test Description");

        // Act
        var result = await _mediator.Send(command);

        // Assert
        result.Should().NotBeNull();
        result.Title.Should().Be("Test Todo");
        result.Description.Should().Be("Test Description");
        result.IsCompleted.Should().BeFalse();
        result.Id.Should().BeGreaterThan(0);

        // Verify in database
        var savedTodo = await _context.Todos.FirstOrDefaultAsync(t => t.Id == result.Id);
        savedTodo.Should().NotBeNull();
        savedTodo!.Title.Should().Be("Test Todo");
    }

    [Fact]
    public async Task Mediator_ShouldHandleGetTodoByIdQuery_Successfully()
    {
        // Arrange
        var createCommand = new CreateTodoCommand("Query Test Todo", "Query Test Description");
        var createdTodo = await _mediator.Send(createCommand);

        var query = new GetTodoByIdQuery(createdTodo.Id);

        // Act
        var result = await _mediator.Send(query);

        // Assert
        result.Should().NotBeNull();
        result!.Id.Should().Be(createdTodo.Id);
        result.Title.Should().Be("Query Test Todo");
        result.Description.Should().Be("Query Test Description");
    }

    [Fact]
    public async Task Mediator_ShouldHandleGetAllTodosQuery_Successfully()
    {
        // Arrange
        await _mediator.Send(new CreateTodoCommand("Todo 1", "Description 1"));
        await _mediator.Send(new CreateTodoCommand("Todo 2", "Description 2"));

        var query = new GetAllTodosQuery();

        // Act
        var result = await _mediator.Send(query);

        // Assert
        result.Should().NotBeNullOrEmpty();
        result.Should().HaveCountGreaterOrEqualTo(2);
        
        var todos = result.ToList();
        todos.Should().Contain(t => t.Title == "Todo 1");
        todos.Should().Contain(t => t.Title == "Todo 2");
    }

    [Fact]
    public async Task Mediator_ShouldHandleUpdateTodoCommand_Successfully()
    {
        // Arrange
        var createCommand = new CreateTodoCommand("Original Title", "Original Description");
        var createdTodo = await _mediator.Send(createCommand);

        var updateCommand = new UpdateTodoCommand(createdTodo.Id, "Updated Title", "Updated Description", true);

        // Act
        var result = await _mediator.Send(updateCommand);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(createdTodo.Id);
        result.Title.Should().Be("Updated Title");
        result.Description.Should().Be("Updated Description");
        result.IsCompleted.Should().BeTrue();

        // Verify in database
        var updatedTodo = await _context.Todos.FirstOrDefaultAsync(t => t.Id == createdTodo.Id);
        updatedTodo.Should().NotBeNull();
        updatedTodo!.Title.Should().Be("Updated Title");
        updatedTodo.IsCompleted.Should().BeTrue();
    }

    [Fact]
    public async Task Mediator_ShouldHandleDeleteTodoCommand_Successfully()
    {
        // Arrange
        var createCommand = new CreateTodoCommand("To Be Deleted", "Will be deleted");
        var createdTodo = await _mediator.Send(createCommand);

        var deleteCommand = new DeleteTodoCommand(createdTodo.Id);

        // Act
        await _mediator.Send(deleteCommand);

        // Assert - Verify todo is deleted from database
        var deletedTodo = await _context.Todos.FirstOrDefaultAsync(t => t.Id == createdTodo.Id);
        deletedTodo.Should().BeNull();
    }

    [Fact]
    public async Task Mediator_ShouldHandleComplexWorkflow_Successfully()
    {
        // Arrange & Act - Create multiple todos
        var todo1 = await _mediator.Send(new CreateTodoCommand("Work Todo", "Complete work tasks"));
        var todo2 = await _mediator.Send(new CreateTodoCommand("Personal Todo", "Personal tasks"));

        // Update first todo to completed
        var updatedTodo1 = await _mediator.Send(new UpdateTodoCommand(todo1.Id, todo1.Title, todo1.Description, true));

        // Get all todos
        var allTodos = await _mediator.Send(new GetAllTodosQuery());

        // Get specific todo
        var retrievedTodo = await _mediator.Send(new GetTodoByIdQuery(todo2.Id));

        // Delete one todo
        await _mediator.Send(new DeleteTodoCommand(todo1.Id));

        // Get remaining todos
        var remainingTodos = await _mediator.Send(new GetAllTodosQuery());

        // Assert
        updatedTodo1.IsCompleted.Should().BeTrue();
        
        allTodos.Should().HaveCountGreaterOrEqualTo(2);
        retrievedTodo.Should().NotBeNull();
        retrievedTodo!.Title.Should().Be("Personal Todo");

        var remainingList = remainingTodos.ToList();
        remainingList.Should().NotContain(t => t.Id == todo1.Id);
        remainingList.Should().Contain(t => t.Id == todo2.Id);
    }

    [Fact]
    public async Task Mediator_UpdateNonExistentTodo_ShouldThrowArgumentException()
    {
        // Arrange
        var updateCommand = new UpdateTodoCommand(999, "Title", "Description", false);

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _mediator.Send(updateCommand));
    }

    public void Dispose()
    {
        _context.Dispose();
        _serviceProvider.Dispose();
    }
}
