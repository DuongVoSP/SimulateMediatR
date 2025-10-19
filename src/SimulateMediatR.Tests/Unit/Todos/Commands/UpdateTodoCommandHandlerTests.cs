using AutoFixture;
using FluentAssertions;
using Moq;
using SimulateMediatR.Application.Todos.Commands;
using SimulateMediatR.Domain.Entities;
using SimulateMediatR.Domain.Interfaces;
using Xunit;

namespace SimulateMediatR.Tests.Unit.Todos.Commands;

public class UpdateTodoCommandHandlerTests
{
    private readonly Fixture _fixture;
    private readonly Mock<ITodoRepository> _mockRepository;
    private readonly UpdateTodoCommandHandler _handler;

    public UpdateTodoCommandHandlerTests()
    {
        _fixture = new Fixture();
        _mockRepository = new Mock<ITodoRepository>();
        _handler = new UpdateTodoCommandHandler(_mockRepository.Object);
    }

    [Fact]
    public async Task Handle_WithValidCommand_ShouldReturnUpdatedTodoDto()
    {
        // Arrange
        var existingTodo = new Todo
        {
            Id = 1,
            Title = "Old Title",
            Description = "Old Description",
            IsCompleted = false,
            CreatedAt = DateTime.UtcNow.AddDays(-1),
            UpdatedAt = DateTime.UtcNow.AddDays(-1)
        };

        var command = new UpdateTodoCommand(1, "New Title", "New Description", true);

        _mockRepository.Setup(x => x.GetByIdAsync(1))
                      .ReturnsAsync(existingTodo);

        _mockRepository.Setup(x => x.UpdateAsync(It.IsAny<Todo>()))
                      .Returns(Task.CompletedTask);

        // Act
        var result = await _handler.Handle(command);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(1);
        result.Title.Should().Be("New Title");
        result.Description.Should().Be("New Description");
        result.IsCompleted.Should().BeTrue();

        _mockRepository.Verify(x => x.GetByIdAsync(1), Times.Once);
        _mockRepository.Verify(x => x.UpdateAsync(It.Is<Todo>(t => 
            t.Id == 1 && 
            t.Title == "New Title" && 
            t.Description == "New Description" && 
            t.IsCompleted == true)), Times.Once);
    }

    [Fact]
    public async Task Handle_WithNonExistentTodo_ShouldThrowArgumentException()
    {
        // Arrange
        var command = new UpdateTodoCommand(999, "Title", "Description", false);

        _mockRepository.Setup(x => x.GetByIdAsync(999))
                      .ReturnsAsync((Todo?)null);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(() => _handler.Handle(command));
        exception.Message.Should().Contain("Todo with ID 999 not found");
        
        _mockRepository.Verify(x => x.GetByIdAsync(999), Times.Once);
        _mockRepository.Verify(x => x.UpdateAsync(It.IsAny<Todo>()), Times.Never);
    }

    [Fact]
    public async Task Handle_WithValidCommand_ShouldUpdateTimestamp()
    {
        // Arrange
        var existingTodo = new Todo
        {
            Id = 1,
            Title = "Old Title",
            Description = "Old Description",
            IsCompleted = false,
            CreatedAt = DateTime.UtcNow.AddDays(-1),
            UpdatedAt = DateTime.UtcNow.AddDays(-1)
        };

        var command = new UpdateTodoCommand(1, "New Title", "New Description", true);

        _mockRepository.Setup(x => x.GetByIdAsync(1))
                      .ReturnsAsync(existingTodo);

        var beforeCall = DateTime.UtcNow;

        // Act
        await _handler.Handle(command);

        // Assert
        _mockRepository.Verify(x => x.UpdateAsync(It.Is<Todo>(t => 
            t.UpdatedAt >= beforeCall)), Times.Once);
    }
}
