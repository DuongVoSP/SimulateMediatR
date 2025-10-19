using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using SimulateMediatR.Domain.Entities;
using SimulateMediatR.Infrastructure.Data;
using SimulateMediatR.Infrastructure.Repositories;
using Xunit;

namespace SimulateMediatR.Tests.Integration.Infrastructure;

public class TodoRepositoryTests : IDisposable
{
    private readonly TodoDbContext _context;
    private readonly TodoRepository _repository;

    public TodoRepositoryTests()
    {
        var options = new DbContextOptionsBuilder<TodoDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new TodoDbContext(options);
        _repository = new TodoRepository(_context);
    }

    [Fact]
    public async Task AddAsync_ShouldCreateNewTodo()
    {
        // Arrange
        var todo = new Todo
        {
            Title = "Test Todo",
            Description = "Test Description",
            IsCompleted = false,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        // Act
        var result = await _repository.AddAsync(todo);

        // Assert
        result.Should().NotBeNull();
        result.Title.Should().Be("Test Todo");
        result.Description.Should().Be("Test Description");
        result.IsCompleted.Should().BeFalse();

        var savedTodo = await _context.Todos.FirstOrDefaultAsync(t => t.Id == result.Id);
        savedTodo.Should().NotBeNull();
        savedTodo!.Title.Should().Be("Test Todo");
    }

    [Fact]
    public async Task GetByIdAsync_WithExistingTodo_ShouldReturnTodo()
    {
        // Arrange
        var todo = new Todo
        {
            Title = "Existing Todo",
            Description = "Existing Description",
            IsCompleted = false,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.Todos.Add(todo);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetByIdAsync(todo.Id);

        // Assert
        result.Should().NotBeNull();
        result!.Title.Should().Be("Existing Todo");
        result.Description.Should().Be("Existing Description");
    }

    [Fact]
    public async Task GetByIdAsync_WithNonExistentTodo_ShouldReturnNull()
    {
        // Act
        var result = await _repository.GetByIdAsync(999);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnAllTodos()
    {
        // Arrange
        var todos = new List<Todo>
        {
            new() 
            { 
                Title = "Todo 1", 
                Description = "Description 1", 
                IsCompleted = false,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new() 
            { 
                Title = "Todo 2", 
                Description = "Description 2", 
                IsCompleted = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            }
        };

        _context.Todos.AddRange(todos);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetAllAsync();

        // Assert
        result.Should().HaveCount(2);
        result.Select(t => t.Title).Should().Contain("Todo 1").And.Contain("Todo 2");
    }

    [Fact]
    public async Task UpdateAsync_ShouldUpdateExistingTodo()
    {
        // Arrange
        var todo = new Todo
        {
            Title = "Original Title",
            Description = "Original Description",
            IsCompleted = false,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.Todos.Add(todo);
        await _context.SaveChangesAsync();

        // Act
        todo.Title = "Updated Title";
        todo.Description = "Updated Description";
        todo.IsCompleted = true;
        todo.UpdatedAt = DateTime.UtcNow;

        await _repository.UpdateAsync(todo);

        // Assert
        var updatedTodo = await _context.Todos.FirstOrDefaultAsync(t => t.Id == todo.Id);
        updatedTodo.Should().NotBeNull();
        updatedTodo!.Title.Should().Be("Updated Title");
        updatedTodo.Description.Should().Be("Updated Description");
        updatedTodo.IsCompleted.Should().BeTrue();
    }

    [Fact]
    public async Task DeleteAsync_WithExistingTodo_ShouldRemoveTodo()
    {
        // Arrange
        var todo = new Todo
        {
            Title = "To Be Deleted",
            Description = "Will be deleted",
            IsCompleted = false,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.Todos.Add(todo);
        await _context.SaveChangesAsync();

        // Act
        await _repository.DeleteAsync(todo.Id);

        // Assert
        var deletedTodo = await _context.Todos.FirstOrDefaultAsync(t => t.Id == todo.Id);
        deletedTodo.Should().BeNull();
    }

    [Fact]
    public async Task DeleteAsync_WithNonExistentTodo_ShouldNotThrow()
    {
        // Act
        await _repository.DeleteAsync(999);

        // Assert - no exception should be thrown
        true.Should().BeTrue();
    }

    [Fact]
    public async Task GetCompletedAsync_ShouldReturnOnlyCompletedTodos()
    {
        // Arrange
        var todos = new List<Todo>
        {
            new() 
            { 
                Title = "Completed Todo", 
                Description = "Completed", 
                IsCompleted = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new() 
            { 
                Title = "Pending Todo", 
                Description = "Pending", 
                IsCompleted = false,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            }
        };

        _context.Todos.AddRange(todos);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetCompletedAsync();

        // Assert
        result.Should().HaveCount(1);
        result.First().Title.Should().Be("Completed Todo");
        result.First().IsCompleted.Should().BeTrue();
    }

    [Fact]
    public async Task GetPendingAsync_ShouldReturnOnlyPendingTodos()
    {
        // Arrange
        var todos = new List<Todo>
        {
            new() 
            { 
                Title = "Completed Todo", 
                Description = "Completed", 
                IsCompleted = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new() 
            { 
                Title = "Pending Todo", 
                Description = "Pending", 
                IsCompleted = false,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            }
        };

        _context.Todos.AddRange(todos);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetPendingAsync();

        // Assert
        result.Should().HaveCount(1);
        result.First().Title.Should().Be("Pending Todo");
        result.First().IsCompleted.Should().BeFalse();
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}
