using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SimulateMediatR.Application.Common;
using SimulateMediatR.Application.Common.Interfaces;
using SimulateMediatR.Domain.Interfaces;
using SimulateMediatR.Infrastructure.Data;
using SimulateMediatR.Infrastructure.Repositories;

namespace SimulateMediatR.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<TodoDbContext>(options =>
        {
            // For demo purposes, using in-memory DB
            // In production, you would use: options.UseSqlServer(connectionString)
            options.UseInMemoryDatabase("TodoDb");
        });

        services.AddScoped<ITodoRepository, TodoRepository>();
        
        return services;
    }
}
