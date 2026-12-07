using Utilities.Numerics;

namespace Utilities.Tests.Numerics;

/// <summary>
///     Tests associated with <see cref="LinearSolver"/>.
/// </summary>
public sealed class LinearSolverTests
{
    [Fact]
    public void Solve_ConsistentSystem_ReturnsExpectedSolution()
    {
        // Arrange
        var coefficients = new double[,]
        {
            { 1, -2,  1,  0 }, // 1x - 2y + 1z =  0
            { 2,  1, -3,  5 }, // 2x + 1y - 3z =  5
            { 4, -7,  1, -1 }  // 4x - 7y + 1x = -1
        };
        var expected = new double[] { 3, 2, 1 }; // Solution: x=3, y=2, z=1

        // Act
        var actual = LinearSolver.Solve(coefficients, epsilon: double.Epsilon);

        // Assert
        Assert.Equal(expected[0], actual[0], precision: 3);
        Assert.Equal(expected[1], actual[1], precision: 3);
        Assert.Equal(expected[2], actual[2], precision: 3);
    }

    [Fact]
    public void Solve_InconsistentSystem_ThrowsException()
    {
        // Arrange
        var coefficients = new double[,]
        {
            { 1,  1, -3, 4 }, // 1x + 1y - 3z = 4
            { 1,  0, -2, 1 }, // 1x + 0y - 2z = 1
            { 0, -1,  1, 2 }  // 0x - 1y + 1z = 2
        };
        
        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => LinearSolver.Solve(coefficients, epsilon: double.Epsilon));
    }

    [Fact]
    public void Solve_UnderdeterminedSystem_ThrowsException()
    {
        // Arrange
        var coefficients = new double[,]
        {
            { 1, 1, 2 }, // 1x + 1y = 2
            { 2, 2, 4 }  // 2x + 2y = 4
        };

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => LinearSolver.Solve(coefficients, epsilon: double.Epsilon));
    }

    [Fact]
    public void SolveDetermined_UnderdeterminedSystem_ReturnsOnlyDeterminedVariables()
    {
        // Arrange
        var coefficients = new double[,]
        {
            { 1, -1, 0, 0, 1 }, // 1x - 1y + 0z + 0w = 1
            { 1,  1, 0, 0, 5 }, // 1x + 1y + 0z + 0w = 5
            { 0,  0, 1, 1, 4 }  // 0x + 0y + 1z + 1w = 4
        };

        // Act
        var actual = LinearSolver.SolveDetermined(coefficients, epsilon: 1e-9);

        // Assert
        Assert.Equal([0, 1], actual.Keys.Order());
        Assert.Equal(3, actual[0], precision: 3);
        Assert.Equal(2, actual[1], precision: 3);
    }

    [Fact]
    public void SolveDetermined_OverdeterminedConsistentSystem_ReturnsExpectedSolution()
    {
        // Arrange
        var coefficients = new double[,]
        {
            { 1,  1, 3 }, // 1x + 1y = 3
            { 1, -1, 1 }, // 1x - 1y = 1
            { 2,  1, 5 }  // 2x + 1y = 5
        };

        // Act
        var actual = LinearSolver.SolveDetermined(coefficients, epsilon: 1e-9);

        // Assert
        Assert.Equal(2, actual.Count);
        Assert.Equal(2, actual[0], precision: 3);
        Assert.Equal(1, actual[1], precision: 3);
    }

    [Fact]
    public void SolveDetermined_InconsistentSystem_ThrowsException()
    {
        // Arrange
        var coefficients = new double[,]
        {
            { 1, 1, 1 }, // 1x + 1y = 1
            { 1, 1, 2 }  // 1x + 1y = 2
        };

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => LinearSolver.SolveDetermined(coefficients, epsilon: 1e-9));
    }
}