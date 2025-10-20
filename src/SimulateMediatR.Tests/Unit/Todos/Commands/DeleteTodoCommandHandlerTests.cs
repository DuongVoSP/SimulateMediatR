using AutoFixture;
using FluentAssertions;
using Moq;
using SimulateMediatR.Application.Common;
using SimulateMediatR.Application.Todos.Commands;
using SimulateMediatR.Domain.Interfaces;
using Xunit;

namespace SimulateMediatR.Tests.Unit.Todos.Commands;

public class DeleteTodoCommandHandlerTests
{
    private readonly Fixture _fixture;
    private readonly Mock<ITodoRepository> _mockRepository;
    private readonly DeleteTodoCommandHandler _handler;

    public DeleteTodoCommandHandlerTests()
    {
        _fixture = new Fixture();
        _mockRepository = new Mock<ITodoRepository>();
        _handler = new DeleteTodoCommandHandler(_mockRepository.Object);
    }

    [Fact]
    public async Task Handle_WithValidCommand_ShouldCallRepositoryDelete()
    {
        // Arrange
        var command = new DeleteTodoCommand(1);

        _mockRepository.Setup(x => x.DeleteAsync(1))
                      .Returns(Task.CompletedTask);

        // Act
        var result = await _handler.Handle(command);

        // Assert
        result.Should().Be(SimulateMediatR.Application.Common.Unit.Value);
        _mockRepository.Verify(x => x.DeleteAsync(1), Times.Once);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(100)]
    [InlineData(999)]
    public async Task Handle_WithDifferentIds_ShouldCallRepositoryWithCorrectId(int id)
    {
        // Arrange
        var command = new DeleteTodoCommand(id);

        _mockRepository.Setup(x => x.DeleteAsync(id))
                      .Returns(Task.CompletedTask);

        // Act
        await _handler.Handle(command);

        // Assert
        _mockRepository.Verify(x => x.DeleteAsync(id), Times.Once);
    }
}
