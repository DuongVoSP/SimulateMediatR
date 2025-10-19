using AutoFixture;
using SimulateMediatR.Application.Todos.Models;
using SimulateMediatR.Domain.Entities;

namespace SimulateMediatR.Tests.Common;

public static class TestFixtures
{
    private static readonly Fixture _fixture = new();

    public static Todo CreateTodo(
        int id = 1,
        string? title = null,
        string? description = null,
        bool isCompleted = false,
        DateTime? createdAt = null,
        DateTime? updatedAt = null)
    {
        return new Todo
        {
            Id = id,
            Title = title ?? $"Test Todo {id}",
            Description = description ?? $"Test Description {id}",
            IsCompleted = isCompleted,
            CreatedAt = createdAt ?? DateTime.UtcNow,
            UpdatedAt = updatedAt ?? DateTime.UtcNow
        };
    }

    public static TodoDto CreateTodoDto(
        int id = 1,
        string? title = null,
        string? description = null,
        bool isCompleted = false,
        DateTime? createdAt = null,
        DateTime? updatedAt = null)
    {
        return new TodoDto
        {
            Id = id,
            Title = title ?? $"Test Todo {id}",
            Description = description ?? $"Test Description {id}",
            IsCompleted = isCompleted,
            CreatedAt = createdAt ?? DateTime.UtcNow,
            UpdatedAt = updatedAt ?? DateTime.UtcNow
        };
    }

    public static CreateTodoDto CreateCreateTodoDto(string? title = null, string? description = null)
    {
        return new CreateTodoDto
        {
            Title = title ?? _fixture.Create<string>(),
            Description = description ?? _fixture.Create<string>()
        };
    }

    public static UpdateTodoDto CreateUpdateTodoDto(
        int id = 1,
        string? title = null,
        string? description = null,
        bool isCompleted = false)
    {
        return new UpdateTodoDto
        {
            Id = id,
            Title = title ?? $"Updated Todo {id}",
            Description = description ?? $"Updated Description {id}",
            IsCompleted = isCompleted
        };
    }

    public static List<Todo> CreateTodoList(int count = 3)
    {
        var todos = new List<Todo>();
        for (int i = 1; i <= count; i++)
        {
            todos.Add(CreateTodo(i, $"Todo {i}", $"Description {i}", i % 2 == 0));
        }
        return todos;
    }

    public static List<TodoDto> CreateTodoDtoList(int count = 3)
    {
        var todos = new List<TodoDto>();
        for (int i = 1; i <= count; i++)
        {
            todos.Add(CreateTodoDto(i, $"Todo {i}", $"Description {i}", i % 2 == 0));
        }
        return todos;
    }
}
