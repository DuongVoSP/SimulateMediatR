using Microsoft.AspNetCore.Mvc;
using SimulateMediatR.Application.Common.Interfaces;
using SimulateMediatR.Application.Todos.Commands;
using SimulateMediatR.Application.Todos.Models;
using SimulateMediatR.Application.Todos.Queries;

namespace SimulateMediatR.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TodosController : ControllerBase
{
    private readonly IMediator _mediator;

    public TodosController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TodoDto>>> GetAllTodos()
    {
        var query = new GetAllTodosQuery();
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<TodoDto>> GetTodoById(int id)
    {
        var query = new GetTodoByIdQuery(id);
        var result = await _mediator.Send(query);
        
        if (result == null)
            return NotFound();

        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<TodoDto>> CreateTodo(CreateTodoDto dto)
    {
        var command = new CreateTodoCommand(dto.Title, dto.Description);
        var result = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetTodoById), new { id = result.Id }, result);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<TodoDto>> UpdateTodo(int id, UpdateTodoDto dto)
    {
        if (id != dto.Id)
            return BadRequest("ID mismatch");

        var command = new UpdateTodoCommand(dto.Id, dto.Title, dto.Description, dto.IsCompleted);
        var result = await _mediator.Send(command);
        return Ok(result);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteTodo(int id)
    {
        var command = new DeleteTodoCommand(id);
        await _mediator.Send(command);
        return NoContent();
    }
}
