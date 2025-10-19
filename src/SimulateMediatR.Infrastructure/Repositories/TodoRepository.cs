using Microsoft.EntityFrameworkCore;
using SimulateMediatR.Domain.Entities;
using SimulateMediatR.Domain.Interfaces;
using SimulateMediatR.Infrastructure.Data;

namespace SimulateMediatR.Infrastructure.Repositories;

public class TodoRepository : ITodoRepository
{
    private readonly TodoDbContext _context;

    public TodoRepository(TodoDbContext context)
    {
        _context = context;
    }

    public async Task<Todo?> GetByIdAsync(int id)
    {
        return await _context.Todos.FindAsync(id);
    }

    public async Task<IEnumerable<Todo>> GetAllAsync()
    {
        return await _context.Todos.ToListAsync();
    }

    public async Task<Todo> AddAsync(Todo entity)
    {
        _context.Todos.Add(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task UpdateAsync(Todo entity)
    {
        _context.Todos.Update(entity);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var todo = await _context.Todos.FindAsync(id);
        if (todo != null)
        {
            _context.Todos.Remove(todo);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<IEnumerable<Todo>> GetCompletedAsync()
    {
        return await _context.Todos.Where(t => t.IsCompleted).ToListAsync();
    }

    public async Task<IEnumerable<Todo>> GetPendingAsync()
    {
        return await _context.Todos.Where(t => !t.IsCompleted).ToListAsync();
    }
}
