using FluentAssertions;
using SimulateMediatR.Application.Common;
using Xunit;
using Unit = SimulateMediatR.Application.Common.Unit;
namespace SimulateMediatR.Tests.Unit.Common;

public class UnitTests
{
    [Fact]
    public void Unit_ShouldBeEquatable()
    {
        // Arrange
        var unit1 = SimulateMediatR.Application.Common.Unit.Value;
        var unit2 = SimulateMediatR.Application.Common.Unit.Value;

        // Act & Assert
        unit1.Equals(unit2).Should().BeTrue();
        unit1.Should().Be(unit2);
        (unit1 == unit2).Should().BeTrue();
        (unit1 != unit2).Should().BeFalse();
    }

    [Fact]
    public void Unit_Equals_WithNull_ShouldReturnFalse()
    {
        // Arrange
        var unit = SimulateMediatR.Application.Common.Unit.Value;

        // Act
        var result = unit.Equals(null);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void Unit_Equals_WithDifferentType_ShouldReturnFalse()
    {
        // Arrange
        var unit = SimulateMediatR.Application.Common.Unit.Value;
        var differentObject = new object();

        // Act
        var result = unit.Equals(differentObject);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void Unit_GetHashCode_ShouldReturnConsistentValue()
    {
        // Arrange
        var unit1 = SimulateMediatR.Application.Common.Unit.Value;
        var unit2 = SimulateMediatR.Application.Common.Unit.Value;

        // Act
        var hash1 = unit1.GetHashCode();
        var hash2 = unit2.GetHashCode();

        // Assert
        hash1.Should().Be(hash2);
        hash1.Should().Be(0); // Unit should always return 0 for hash code
    }

    [Fact]
    public void Unit_ToString_ShouldReturnExpectedString()
    {
        // Arrange
        var unit = SimulateMediatR.Application.Common.Unit.Value;

        // Act
        var result = unit.ToString();

        // Assert
        result.Should().Be("()");
    }
}
