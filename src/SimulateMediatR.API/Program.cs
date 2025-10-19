using Microsoft.EntityFrameworkCore;
using SimulateMediatR.Application.Common;
using SimulateMediatR.Application.Common.Interfaces;
using SimulateMediatR.Application.Todos.Commands;
using SimulateMediatR.Application.Todos.Models;
using SimulateMediatR.Application.Todos.Queries;
using SimulateMediatR.Domain.Entities;
using SimulateMediatR.Infrastructure;
using SimulateMediatR.Infrastructure.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Add Infrastructure
builder.Services.AddInfrastructure("Server=(localdb)\\mssqllocaldb;Database=TodoDb;Trusted_Connection=true;MultipleActiveResultSets=true;");

// Add custom MediatR-like pattern
builder.Services.AddScoped<IMediator, Mediator>();

// Register handlers manually
builder.Services.AddScoped<IRequestHandler<GetAllTodosQuery, IEnumerable<TodoDto>>, GetAllTodosQueryHandler>();
builder.Services.AddScoped<IRequestHandler<GetTodoByIdQuery, TodoDto?>, GetTodoByIdQueryHandler>();
builder.Services.AddScoped<IRequestHandler<CreateTodoCommand, TodoDto>, CreateTodoCommandHandler>();
builder.Services.AddScoped<IRequestHandler<UpdateTodoCommand, TodoDto>, UpdateTodoCommandHandler>();
builder.Services.AddScoped<IRequestHandler<DeleteTodoCommand, Unit>, DeleteTodoCommandHandler>();

// Add Entity Framework
builder.Services.AddDbContext<TodoDbContext>(options =>
    options.UseInMemoryDatabase("TodoDb"));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

// Seed database
await SeedDatabase(app);

app.Run();


static async Task SeedDatabase(WebApplication app)
{
    using var scope = app.Services.CreateScope();
    var context = scope.ServiceProvider.GetRequiredService<TodoDbContext>();
    
    await context.Database.EnsureCreatedAsync();
    
    if (!context.Todos.Any())
    {
        context.Todos.AddRange(
            new Todo
            {
                Id = 1,
                Title = "Sample Todo 1",
                Description = "This is a sample todo item for demonstration",
                IsCompleted = false,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new Todo
            {
                Id = 2,
                Title = "Sample Todo 2",
                Description = "This is another sample todo item",
                IsCompleted = true,
                CreatedAt = DateTime.UtcNow.AddDays(-1),
                UpdatedAt = DateTime.UtcNow.AddDays(-1)
            }
        );
        await context.SaveChangesAsync();
    }
}
