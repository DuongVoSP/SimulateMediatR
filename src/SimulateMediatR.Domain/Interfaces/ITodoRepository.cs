using SimulateMediatR.Domain.Entities;

namespace SimulateMediatR.Domain.Interfaces;

public interface ITodoRepository : IRepository<Todo>
{
    Task<IEnumerable<Todo>> GetCompletedAsync();
    Task<IEnumerable<Todo>> GetPendingAsync();
}
