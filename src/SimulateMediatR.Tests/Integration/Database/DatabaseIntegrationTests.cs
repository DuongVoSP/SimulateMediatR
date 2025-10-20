using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SimulateMediatR.Domain.Entities;
using SimulateMediatR.Infrastructure.Data;
using SimulateMediatR.API;
using Xunit;
using Microsoft.AspNetCore.Hosting;
using Microsoft.VisualStudio.TestPlatform.TestHost;

namespace SimulateMediatR.Tests.Integration.Database;

public class DatabaseIntegrationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    public DatabaseIntegrationTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Database_ShouldSupportFullCRUDOperations()
    {
        // Arrange
        using var scope = _factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<TodoDbContext>();

        // Act & Assert - Create
        var todo = new Todo
        {
            Title = "Integration Test Todo",
            Description = "This is a database integration test",
            IsCompleted = false,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        context.Todos.Add(todo);
        await context.SaveChangesAsync();

        todo.Id.Should().BeGreaterThan(0);

        // Read
        var retrievedTodo = await context.Todos.FirstOrDefaultAsync(t => t.Id == todo.Id);
        retrievedTodo.Should().NotBeNull();
        retrievedTodo!.Title.Should().Be("Integration Test Todo");

        // Update
        retrievedTodo.Title = "Updated Integration Test Todo";
        retrievedTodo.IsCompleted = true;
        retrievedTodo.UpdatedAt = DateTime.UtcNow;
        
        await context.SaveChangesAsync();

        var updatedTodo = await context.Todos.FirstOrDefaultAsync(t => t.Id == todo.Id);
        updatedTodo.Should().NotBeNull();
        updatedTodo!.Title.Should().Be("Updated Integration Test Todo");
        updatedTodo.IsCompleted.Should().BeTrue();

        // Delete
        context.Todos.Remove(updatedTodo);
        await context.SaveChangesAsync();

        var deletedTodo = await context.Todos.FirstOrDefaultAsync(t => t.Id == todo.Id);
        deletedTodo.Should().BeNull();
    }

    [Fact]
    public async Task Database_ShouldHandleMultipleOperations()
    {
        // Arrange
        using var scope = _factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<TodoDbContext>();

        // Act
        var todos = new List<Todo>
        {
            new() { Title = "Todo 1", Description = "First todo", IsCompleted = false, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new() { Title = "Todo 2", Description = "Second todo", IsCompleted = true, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new() { Title = "Todo 3", Description = "Third todo", IsCompleted = false, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow }
        };

        context.Todos.AddRange(todos);
        await context.SaveChangesAsync();

        // Assert
        var savedTodos = await context.Todos.ToListAsync();
        savedTodos.Should().HaveCountGreaterOrEqualTo(3);

        var completedTodos = savedTodos.Where(t => t.IsCompleted).ToList();
        completedTodos.Should().NotBeEmpty();

        var pendingTodos = savedTodos.Where(t => !t.IsCompleted).ToList();
        pendingTodos.Should().NotBeEmpty();
    }
}

public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            // Remove the existing DbContext
            var descriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(DbContextOptions<TodoDbContext>));
            if (descriptor != null)
            {
                services.Remove(descriptor);
            }

            // Add a fresh in-memory database for each test
            services.AddDbContext<TodoDbContext>(options =>
            {
                options.UseInMemoryDatabase("TestDb_" + Guid.NewGuid().ToString());
            });
        });
    }
}
