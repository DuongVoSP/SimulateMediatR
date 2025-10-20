using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SimulateMediatR.Application.Todos.Models;
using SimulateMediatR.Infrastructure.Data;
using SimulateMediatR.API;
using Xunit;
using Microsoft.VisualStudio.TestPlatform.TestHost;

namespace SimulateMediatR.Tests.Integration.API;

public class TodosControllerTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;

    public TodosControllerTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory.WithWebHostBuilder(builder =>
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

                // Add in-memory database
                services.AddDbContext<TodoDbContext>(options =>
                {
                    options.UseInMemoryDatabase("TestDb_" + Guid.NewGuid().ToString());
                });
            });
        });

        _client = _factory.CreateClient();
    }

    [Fact]
    public async Task GetAllTodos_ShouldReturnOkWithTodos()
    {
        // Act
        var response = await _client.GetAsync("/api/todos");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var todos = await response.Content.ReadFromJsonAsync<List<TodoDto>>();
        todos.Should().NotBeNull();
        todos!.Should().HaveCount(2); // From seeded data
        
        var todo1 = todos?.FirstOrDefault(t => t.Title == "Sample Todo 1");
        todo1.Should().NotBeNull();
        todo1!.IsCompleted.Should().BeFalse();
    }

    [Fact]
    public async Task GetTodoById_WithExistingId_ShouldReturnOk()
    {
        // Act
        var response = await _client.GetAsync("/api/todos/1");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var todo = await response.Content.ReadFromJsonAsync<TodoDto>();
        todo.Should().NotBeNull();
        todo!.Id.Should().Be(1);
        todo.Title.Should().Be("Sample Todo 1");
    }

    [Fact]
    public async Task GetTodoById_WithNonExistentId_ShouldReturnNotFound()
    {
        // Act
        var response = await _client.GetAsync("/api/todos/999");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task CreateTodo_WithValidData_ShouldReturnCreated()
    {
        // Arrange
        var createDto = new CreateTodoDto
        {
            Title = "New Test Todo",
            Description = "New test description"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/todos", createDto);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        
        var createdTodo = await response.Content.ReadFromJsonAsync<TodoDto>();
        createdTodo.Should().NotBeNull();
        createdTodo!.Title.Should().Be("New Test Todo");
        createdTodo.Description.Should().Be("New test description");
        createdTodo.IsCompleted.Should().BeFalse();
        createdTodo.Id.Should().BeGreaterThan(0);

        // Verify Location header
        response.Headers.Location.Should().NotBeNull();
        response.Headers.Location!.ToString().Should().Contain("/api/todos/");
    }

    [Fact]
    public async Task UpdateTodo_WithValidData_ShouldReturnOk()
    {
        // Arrange
        var updateDto = new UpdateTodoDto
        {
            Id = 1,
            Title = "Updated Todo",
            Description = "Updated description",
            IsCompleted = true
        };

        // Act
        var response = await _client.PutAsJsonAsync("/api/todos/1", updateDto);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var updatedTodo = await response.Content.ReadFromJsonAsync<TodoDto>();
        updatedTodo.Should().NotBeNull();
        updatedTodo!.Id.Should().Be(1);
        updatedTodo.Title.Should().Be("Updated Todo");
        updatedTodo.Description.Should().Be("Updated description");
        updatedTodo.IsCompleted.Should().BeTrue();
    }

    [Fact]
    public async Task UpdateTodo_WithIdMismatch_ShouldReturnBadRequest()
    {
        // Arrange
        var updateDto = new UpdateTodoDto
        {
            Id = 2,
            Title = "Updated Todo",
            Description = "Updated description",
            IsCompleted = true
        };

        // Act
        var response = await _client.PutAsJsonAsync("/api/todos/1", updateDto);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task DeleteTodo_WithExistingId_ShouldReturnNoContent()
    {
        // Arrange - first create a todo to delete
        var createDto = new CreateTodoDto
        {
            Title = "Todo to Delete",
            Description = "Will be deleted"
        };

        var createResponse = await _client.PostAsJsonAsync("/api/todos", createDto);
        var createdTodo = await createResponse.Content.ReadFromJsonAsync<TodoDto>();

        // Act
        var response = await _client.DeleteAsync($"/api/todos/{createdTodo!.Id}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);

        // Verify it's actually deleted
        var getResponse = await _client.GetAsync($"/api/todos/{createdTodo.Id}");
        getResponse.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task DeleteTodo_WithNonExistentId_ShouldReturnNoContent()
    {
        // Act
        var response = await _client.DeleteAsync("/api/todos/999");

        // Assert - Should still return NoContent as the endpoint doesn't check existence
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }
}
