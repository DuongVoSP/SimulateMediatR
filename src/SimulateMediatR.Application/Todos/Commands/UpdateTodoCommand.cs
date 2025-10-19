using SimulateMediatR.Application.Common.Interfaces;
using SimulateMediatR.Application.Todos.Models;

namespace SimulateMediatR.Application.Todos.Commands;

public class UpdateTodoCommand : IRequest<TodoDto>
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool IsCompleted { get; set; }

    public UpdateTodoCommand(int id, string title, string description, bool isCompleted)
    {
        Id = id;
        Title = title;
        Description = description;
        IsCompleted = isCompleted;
    }
}
