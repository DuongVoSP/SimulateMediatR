using SimulateMediatR.Application.Common.Interfaces;
using SimulateMediatR.Application.Todos.Models;
using SimulateMediatR.Domain.Interfaces;

namespace SimulateMediatR.Application.Todos.Commands;

public class UpdateTodoCommandHandler : IRequestHandler<UpdateTodoCommand, TodoDto>
{
    private readonly ITodoRepository _todoRepository;

    public UpdateTodoCommandHandler(ITodoRepository todoRepository)
    {
        _todoRepository = todoRepository;
    }

    public async Task<TodoDto> Handle(UpdateTodoCommand request, CancellationToken cancellationToken = default)
    {
        var todo = await _todoRepository.GetByIdAsync(request.Id);
        if (todo == null)
        {
            throw new ArgumentException($"Todo with ID {request.Id} not found.");
        }

        todo.Title = request.Title;
        todo.Description = request.Description;
        todo.IsCompleted = request.IsCompleted;
        todo.UpdatedAt = DateTime.UtcNow;

        await _todoRepository.UpdateAsync(todo);
        return MapToDto(todo);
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
