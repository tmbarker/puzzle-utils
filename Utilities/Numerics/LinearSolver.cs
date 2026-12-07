using System.Numerics;

namespace Utilities.Numerics;

/// <summary>
///     A generic utility class for solving linear systems of equations.
/// </summary>
public static class LinearSolver
{
    /// <summary>
    ///     Solve a linear system of equations that has a unique solution. The system may have more equations than
    ///     variables, provided they are consistent.
    /// </summary>
    /// <param name="a">
    ///     The augmented coefficient matrix, with one row per equation and one column per variable, followed by
    ///     the constant column. Coefficients should be of the form:
    ///     <para>
    ///         <b>a₀x + a₁y + a₂z = a₃</b>
    ///     </para>
    ///     The matrix is reduced in place.
    /// </param>
    /// <param name="epsilon">
    ///     The largest magnitude to treat as zero when choosing pivots and determining if the system is consistent
    /// </param>
    /// <typeparam name="T">The type associated with each matrix element</typeparam>
    /// <returns>A vector containing the value of each variable, in column order</returns>
    /// <exception cref="InvalidOperationException">
    ///     The system of equations is inconsistent, or does not uniquely determine every variable
    /// </exception>
    public static T[] Solve<T>(T[,] a, T epsilon) where T : INumber<T>
    {
        var n = a.GetLength(dimension: 1) - 1;
        var determined = SolveDetermined(a, epsilon);

        if (determined.Count < n)
        {
            throw new InvalidOperationException("No unique solution; system is underdetermined.");
        }

        var x = new T[n];
        foreach (var (index, value) in determined)
        {
            x[index] = value;
        }

        return x;
    }

    /// <summary>
    ///     Solve a linear system of equations that may be rectangular or rank-deficient, returning only the
    ///     variables whose values are uniquely determined by the system.
    /// </summary>
    /// <param name="a">
    ///     The augmented coefficient matrix, with one row per equation and one column per variable, followed by
    ///     the constant column. Coefficients should be of the form:
    ///     <para>
    ///         <b>a₀x + a₁y + a₂z = a₃</b>
    ///     </para>
    ///     The matrix is reduced in place.
    /// </param>
    /// <param name="epsilon">
    ///     The largest magnitude to treat as zero when choosing pivots and determining if the system is consistent
    /// </param>
    /// <typeparam name="T">The type associated with each matrix element</typeparam>
    /// <returns>A map from variable index to value, containing only the uniquely determined variables</returns>
    /// <exception cref="InvalidOperationException">The system of equations is inconsistent</exception>
    public static Dictionary<int, T> SolveDetermined<T>(T[,] a, T epsilon) where T : INumber<T>
    {
        var rows = a.GetLength(dimension: 0);
        var cols = a.GetLength(dimension: 1) - 1;
        var pivotColumns = ReduceRowEchelon(a, rows, cols, epsilon);
        var determined = new Dictionary<int, T>();

        //  A pivot variable is determined when its row references no free variables
        //
        for (var row = 0; row < pivotColumns.Count; row++)
        {
            var col = pivotColumns[row];
            var free = false;

            for (var k = col + 1; k < cols && !free; k++)
            {
                free = T.Abs(a[row, k]) > epsilon;
            }

            if (!free)
            {
                determined[col] = a[row, cols];
            }
        }

        return determined;
    }

    private static List<int> ReduceRowEchelon<T>(T[,] a, int rows, int cols, T epsilon) where T : INumber<T>
    {
        var pivotColumns = new List<int>();

        for (var col = 0; col < cols && pivotColumns.Count < rows; col++)
        {
            var row = pivotColumns.Count;

            //  Partial pivoting, skipping columns with no usable pivot as they correspond to free variables
            //
            var pivotRow = row;
            for (var j = row + 1; j < rows; j++)
            {
                if (T.Abs(a[j, col]) > T.Abs(a[pivotRow, col]))
                {
                    pivotRow = j;
                }
            }

            if (T.Abs(a[pivotRow, col]) <= epsilon)
            {
                continue;
            }

            if (pivotRow != row)
            {
                for (var k = col; k <= cols; k++)
                {
                    (a[row, k], a[pivotRow, k]) = (a[pivotRow, k], a[row, k]);
                }
            }

            //  Normalize the pivot row, then eliminate the pivot column from every other row
            //
            var pivot = a[row, col];
            for (var k = col; k <= cols; k++)
            {
                a[row, k] /= pivot;
            }

            for (var j = 0; j < rows; j++)
            {
                var factor = a[j, col];
                if (j == row || T.Abs(factor) <= epsilon)
                {
                    continue;
                }

                for (var k = col; k <= cols; k++)
                {
                    a[j, k] -= factor * a[row, k];
                }
            }

            pivotColumns.Add(col);
        }

        //  Any remaining all-zero row with a non-zero constant indicates an inconsistent system
        //
        for (var j = pivotColumns.Count; j < rows; j++)
        {
            if (T.Abs(a[j, cols]) > epsilon)
            {
                throw new InvalidOperationException("No solution; system is inconsistent.");
            }
        }

        return pivotColumns;
    }
}
