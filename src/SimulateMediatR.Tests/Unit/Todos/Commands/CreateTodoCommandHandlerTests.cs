using AutoFixture;
using FluentAssertions;
using Moq;
using SimulateMediatR.Application.Todos.Commands;
using SimulateMediatR.Application.Todos.Models;
using SimulateMediatR.Domain.Entities;
using SimulateMediatR.Domain.Interfaces;
using Xunit;

namespace SimulateMediatR.Tests.Unit.Todos.Commands;

public class CreateTodoCommandHandlerTests
{
    private readonly Fixture _fixture;
    private readonly Mock<ITodoRepository> _mockRepository;
    private readonly CreateTodoCommandHandler _handler;

    public CreateTodoCommandHandlerTests()
    {
        _fixture = new Fixture();
        _mockRepository = new Mock<ITodoRepository>();
        _handler = new CreateTodoCommandHandler(_mockRepository.Object);
    }

    [Fact]
    public async Task Handle_WithValidCommand_ShouldReturnTodoDto()
    {
        // Arrange
        var command = _fixture.Create<CreateTodoCommand>();
        var createdTodo = new Todo
        {
            Id = 1,
            Title = command.Title,
            Description = command.Description,
            IsCompleted = false,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _mockRepository.Setup(x => x.AddAsync(It.IsAny<Todo>()))
                      .ReturnsAsync(createdTodo);

        // Act
        var result = await _handler.Handle(command);

        // Assert
        result.Should().NotBeNull();
        result.Title.Should().Be(command.Title);
        result.Description.Should().Be(command.Description);
        result.IsCompleted.Should().BeFalse();
        result.Id.Should().Be(1);

        _mockRepository.Verify(x => x.AddAsync(It.Is<Todo>(t => 
            t.Title == command.Title && 
            t.Description == command.Description && 
            !t.IsCompleted)), Times.Once);
    }

    [Fact]
    public async Task Handle_WithValidCommand_ShouldSetCorrectTimestamps()
    {
        // Arrange
        var command = new CreateTodoCommand("Test Title", "Test Description");
        var createdTodo = new Todo
        {
            Id = 1,
            Title = command.Title,
            Description = command.Description,
            IsCompleted = false,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _mockRepository.Setup(x => x.AddAsync(It.IsAny<Todo>()))
                      .ReturnsAsync(createdTodo);

        var beforeCall = DateTime.UtcNow;

        // Act
        await _handler.Handle(command);

        // Assert
        _mockRepository.Verify(x => x.AddAsync(It.Is<Todo>(t => 
            t.CreatedAt >= beforeCall && 
            t.UpdatedAt >= beforeCall)), Times.Once);
    }
}
