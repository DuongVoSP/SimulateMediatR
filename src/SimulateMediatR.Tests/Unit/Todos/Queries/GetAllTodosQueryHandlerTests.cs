using AutoFixture;
using FluentAssertions;
using Moq;
using SimulateMediatR.Application.Todos.Models;
using SimulateMediatR.Application.Todos.Queries;
using SimulateMediatR.Domain.Entities;
using SimulateMediatR.Domain.Interfaces;
using Xunit;

namespace SimulateMediatR.Tests.Unit.Todos.Queries;

public class GetAllTodosQueryHandlerTests
{
    private readonly Fixture _fixture;
    private readonly Mock<ITodoRepository> _mockRepository;
    private readonly GetAllTodosQueryHandler _handler;

    public GetAllTodosQueryHandlerTests()
    {
        _fixture = new Fixture();
        _mockRepository = new Mock<ITodoRepository>();
        _handler = new GetAllTodosQueryHandler(_mockRepository.Object);
    }

    [Fact]
    public async Task Handle_WithValidQuery_ShouldReturnAllTodos()
    {
        // Arrange
        var todos = new List<Todo>
        {
            new() 
            { 
                Id = 1, 
                Title = "Todo 1", 
                Description = "Description 1", 
                IsCompleted = false,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new() 
            { 
                Id = 2, 
                Title = "Todo 2", 
                Description = "Description 2", 
                IsCompleted = true,
                CreatedAt = DateTime.UtcNow.AddDays(-1),
                UpdatedAt = DateTime.UtcNow.AddDays(-1)
            }
        };

        _mockRepository.Setup(x => x.GetAllAsync())
                      .ReturnsAsync(todos);

        var query = new GetAllTodosQuery();

        // Act
        var result = await _handler.Handle(query);

        // Assert
        result.Should().HaveCount(2);
        
        var resultList = result.ToList();
        resultList[0].Id.Should().Be(1);
        resultList[0].Title.Should().Be("Todo 1");
        resultList[0].IsCompleted.Should().BeFalse();
        
        resultList[1].Id.Should().Be(2);
        resultList[1].Title.Should().Be("Todo 2");
        resultList[1].IsCompleted.Should().BeTrue();

        _mockRepository.Verify(x => x.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task Handle_WithEmptyRepository_ShouldReturnEmptyList()
    {
        // Arrange
        _mockRepository.Setup(x => x.GetAllAsync())
                      .ReturnsAsync(new List<Todo>());

        var query = new GetAllTodosQuery();

        // Act
        var result = await _handler.Handle(query);

        // Assert
        result.Should().BeEmpty();
        _mockRepository.Verify(x => x.GetAllAsync(), Times.Once);
    }
}
