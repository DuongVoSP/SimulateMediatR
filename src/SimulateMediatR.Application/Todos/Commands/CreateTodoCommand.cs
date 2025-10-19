using SimulateMediatR.Application.Common.Interfaces;
using SimulateMediatR.Application.Todos.Models;

namespace SimulateMediatR.Application.Todos.Commands;

public class CreateTodoCommand : IRequest<TodoDto>
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    public CreateTodoCommand(string title, string description)
    {
        Title = title;
        Description = description;
    }
}
