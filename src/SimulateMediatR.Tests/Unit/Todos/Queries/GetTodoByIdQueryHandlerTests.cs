using AutoFixture;
using FluentAssertions;
using Moq;
using SimulateMediatR.Application.Todos.Models;
using SimulateMediatR.Application.Todos.Queries;
using SimulateMediatR.Domain.Entities;
using SimulateMediatR.Domain.Interfaces;
using Xunit;

namespace SimulateMediatR.Tests.Unit.Todos.Queries;

public class GetTodoByIdQueryHandlerTests
{
    private readonly Fixture _fixture;
    private readonly Mock<ITodoRepository> _mockRepository;
    private readonly GetTodoByIdQueryHandler _handler;

    public GetTodoByIdQueryHandlerTests()
    {
        _fixture = new Fixture();
        _mockRepository = new Mock<ITodoRepository>();
        _handler = new GetTodoByIdQueryHandler(_mockRepository.Object);
    }

    [Fact]
    public async Task Handle_WithExistingTodo_ShouldReturnTodoDto()
    {
        // Arrange
        var todo = new Todo
        {
            Id = 1,
            Title = "Test Todo",
            Description = "Test Description",
            IsCompleted = false,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _mockRepository.Setup(x => x.GetByIdAsync(1))
                      .ReturnsAsync(todo);

        var query = new GetTodoByIdQuery(1);

        // Act
        var result = await _handler.Handle(query);

        // Assert
        result.Should().NotBeNull();
        result!.Id.Should().Be(1);
        result.Title.Should().Be("Test Todo");
        result.Description.Should().Be("Test Description");
        result.IsCompleted.Should().BeFalse();

        _mockRepository.Verify(x => x.GetByIdAsync(1), Times.Once);
    }

    [Fact]
    public async Task Handle_WithNonExistentTodo_ShouldReturnNull()
    {
        // Arrange
        _mockRepository.Setup(x => x.GetByIdAsync(999))
                      .ReturnsAsync((Todo?)null);

        var query = new GetTodoByIdQuery(999);

        // Act
        var result = await _handler.Handle(query);

        // Assert
        result.Should().BeNull();
        _mockRepository.Verify(x => x.GetByIdAsync(999), Times.Once);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(100)]
    [InlineData(999)]
    public async Task Handle_WithDifferentIds_ShouldCallRepositoryWithCorrectId(int id)
    {
        // Arrange
        var todo = new Todo
        {
            Id = id,
            Title = $"Todo {id}",
            Description = $"Description {id}",
            IsCompleted = false,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _mockRepository.Setup(x => x.GetByIdAsync(id))
                      .ReturnsAsync(todo);

        var query = new GetTodoByIdQuery(id);

        // Act
        var result = await _handler.Handle(query);

        // Assert
        result.Should().NotBeNull();
        result!.Id.Should().Be(id);
        _mockRepository.Verify(x => x.GetByIdAsync(id), Times.Once);
    }
}
