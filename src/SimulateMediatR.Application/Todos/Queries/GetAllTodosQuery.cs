using SimulateMediatR.Application.Common.Interfaces;
using SimulateMediatR.Application.Todos.Models;

namespace SimulateMediatR.Application.Todos.Queries;

public class GetAllTodosQuery : IRequest<IEnumerable<TodoDto>>
{
}
