using SimulateMediatR.Application.Common.Interfaces;
using SimulateMediatR.Application.Todos.Models;
using SimulateMediatR.Domain.Entities;
using SimulateMediatR.Domain.Interfaces;

namespace SimulateMediatR.Application.Todos.Commands;

public class CreateTodoCommandHandler : IRequestHandler<CreateTodoCommand, TodoDto>
{
    private readonly ITodoRepository _todoRepository;

    public CreateTodoCommandHandler(ITodoRepository todoRepository)
    {
        _todoRepository = todoRepository;
    }

    public async Task<TodoDto> Handle(CreateTodoCommand request, CancellationToken cancellationToken = default)
    {
        var todo = new Domain.Entities.Todo
        {
            Title = request.Title,
            Description = request.Description,
            IsCompleted = false,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        var createdTodo = await _todoRepository.AddAsync(todo);
        return MapToDto(createdTodo);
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
