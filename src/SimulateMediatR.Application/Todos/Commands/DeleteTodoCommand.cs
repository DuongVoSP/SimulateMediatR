using SimulateMediatR.Application.Common;
using SimulateMediatR.Application.Common.Interfaces;

namespace SimulateMediatR.Application.Todos.Commands;

public class DeleteTodoCommand : IRequest<Unit>
{
    public int Id { get; set; }

    public DeleteTodoCommand(int id)
    {
        Id = id;
    }
}
