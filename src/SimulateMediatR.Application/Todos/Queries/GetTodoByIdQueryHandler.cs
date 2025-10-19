using SimulateMediatR.Application.Common.Interfaces;
using SimulateMediatR.Application.Todos.Models;
using SimulateMediatR.Domain.Interfaces;

namespace SimulateMediatR.Application.Todos.Queries;

public class GetTodoByIdQueryHandler : IRequestHandler<GetTodoByIdQuery, TodoDto?>
{
    private readonly ITodoRepository _todoRepository;

    public GetTodoByIdQueryHandler(ITodoRepository todoRepository)
    {
        _todoRepository = todoRepository;
    }

    public async Task<TodoDto?> Handle(GetTodoByIdQuery request, CancellationToken cancellationToken = default)
    {
        var todo = await _todoRepository.GetByIdAsync(request.Id);
        return todo == null ? null : MapToDto(todo);
    }

    private static TodoDto MapToDto(Domain.Entities.Todo todo)
    {
        return new TodoDto
        {
            Id = todo.Id,
            Title = todo.Title,
            Description = todo.Description,
            IsCompleted = todo.IsCompleted,
            CreatedAt = todo.CreatedAt,
            UpdatedAt = todo.UpdatedAt
        };
    }
}
