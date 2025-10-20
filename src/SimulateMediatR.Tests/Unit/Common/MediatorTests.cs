using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using SimulateMediatR.Application.Common;
using SimulateMediatR.Application.Common.Interfaces;
using SimulateMediatR.Application.Todos.Commands;
using SimulateMediatR.Application.Todos.Models;
using SimulateMediatR.Application.Todos.Queries;
using Xunit;

namespace SimulateMediatR.Tests.Unit.Common;

public class MediatorTests
{
    private readonly ServiceCollection _services;
    private readonly ServiceProvider _serviceProvider;
    private readonly Mediator _mediator;

    public MediatorTests()
    {
        _services = new ServiceCollection();
        _serviceProvider = _services.BuildServiceProvider();
        _mediator = new Mediator(_serviceProvider);
    }

    [Fact]
    public async Task Send_WithValidRequest_ShouldThrowArgumentNullException_WhenRequestIsNull()
    {
        // Act & Assert
        await Assert.ThrowsAsync<ArgumentNullException>(() => _mediator.Send<IEnumerable<TodoDto>>(null!));
    }

    [Fact]
    public async Task Send_WithIRequest_ShouldThrowArgumentNullException_WhenRequestIsNull()
    {
        // Act & Assert
        await Assert.ThrowsAsync<ArgumentNullException>(() => _mediator.Send((IRequest)null!));
    }

    [Fact]
    public async Task Send_WithValidRequest_ShouldReturnResponse()
    {
        // Arrange
        var mockHandler = new Mock<IRequestHandler<GetAllTodosQuery, IEnumerable<TodoDto>>>();
        var expectedTodos = new List<TodoDto>
        {
            new() { Id = 1, Title = "Test Todo", Description = "Test Description", IsCompleted = false }
        };
        
        mockHandler.Setup(x => x.Handle(It.IsAny<GetAllTodosQuery>(), It.IsAny<CancellationToken>()))
                  .ReturnsAsync(expectedTodos);

        _services.AddScoped(_ => mockHandler.Object);
        var provider = _services.BuildServiceProvider();
        var mediator = new Mediator(provider);

        var query = new GetAllTodosQuery();

        // Act
        var result = await mediator.Send(query);

        // Assert
        result.Should().BeEquivalentTo(expectedTodos);
        mockHandler.Verify(x => x.Handle(query, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Send_WithIRequest_ShouldCallHandler()
    {
        // Arrange
        var mockHandler = new Mock<IRequestHandler<DeleteTodoCommand, SimulateMediatR.Application.Common.Unit>>();
        mockHandler.Setup(x => x.Handle(It.IsAny<DeleteTodoCommand>(), It.IsAny<CancellationToken>()))
                  .ReturnsAsync(SimulateMediatR.Application.Common.Unit.Value);

        _services.AddScoped(_ => mockHandler.Object);
        var provider = _services.BuildServiceProvider();
        var mediator = new Mediator(provider);

        var command = new DeleteTodoCommand(1);

        // Act
        await mediator.Send(command);

        // Assert
        mockHandler.Verify(x => x.Handle(command, It.IsAny<CancellationToken>()), Times.Once);
    }
}
