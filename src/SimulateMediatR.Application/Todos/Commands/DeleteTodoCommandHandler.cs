using SimulateMediatR.Application.Common;
using SimulateMediatR.Application.Common.Interfaces;
using SimulateMediatR.Domain.Interfaces;

namespace SimulateMediatR.Application.Todos.Commands;

public class DeleteTodoCommandHandler : IRequestHandler<DeleteTodoCommand, Unit>
{
    private readonly ITodoRepository _todoRepository;

    public DeleteTodoCommandHandler(ITodoRepository todoRepository)
    {
        _todoRepository = todoRepository;
    }

    public async Task<Unit> Handle(DeleteTodoCommand request, CancellationToken cancellationToken = default)
    {
        await _todoRepository.DeleteAsync(request.Id);
        return Unit.Value;
    }
}
