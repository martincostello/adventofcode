// Copyright (c) Martin Costello, 2015. All rights reserved.
// Licensed under the Apache 2.0 license. See the LICENSE file in the project root for full license information.

namespace MartinCostello.AdventOfCode.Puzzles.Y2026;

/// <summary>
/// A class representing the puzzle for <c>https://adventofcode.com/2026/day/1</c>. This class cannot be inherited.
/// </summary>
[Puzzle(2026, 1, "Dusty Shed", RequiresData = true)]
public sealed class Day01 : Puzzle<int, int>
{
    /// <summary>
    /// Solves the puzzle.
    /// </summary>
    /// <param name="values">The values to solve the puzzle from.</param>
    /// <returns>
    /// The solution.
    /// </returns>
    public static (int Maximum, int Minimum) Solve(IReadOnlyList<string> values)
    {
        ArgumentNullException.ThrowIfNull(values);

        string[] sequence =
        [
            .. values
                .CountBy((p) => p)
                .OrderByDescending((p) => p.Value)
                .Select((p) => p.Key),
        ];

        int maximum = sequence[..3].Aggregate(1, Accumulate);
        int minimum = sequence[^3..].Aggregate(1, Accumulate);

        return (maximum, minimum);

        static int Accumulate(int product, string next) => product * Parse<int>(next);
    }

    /// <inheritdoc />
    protected override async Task<PuzzleResult> SolveCoreAsync(string[] args, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(args);

        var values = await ReadResourceAsLinesAsync(cancellationToken);

        (Solution1, Solution2) = Solve(values);

        if (Verbose)
        {
            Logger.WriteLine("The product of the three IDs which appear most often is {0}.", Solution1);
            Logger.WriteLine("The product of the three IDs which appear least often is {0}.", Solution2);
        }

        return PuzzleResult.Create(Solution1, Solution2);
    }
}
