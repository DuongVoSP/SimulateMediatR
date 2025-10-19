using SimulateMediatR.Application.Common.Interfaces;
using SimulateMediatR.Application.Todos.Models;

namespace SimulateMediatR.Application.Todos.Queries;

public class GetTodoByIdQuery : IRequest<TodoDto?>
{
    public int Id { get; set; }

    public GetTodoByIdQuery(int id)
    {
        Id = id;
    }
}
