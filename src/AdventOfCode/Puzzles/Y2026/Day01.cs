// Copyright (c) Martin Costello, 2015. All rights reserved.
// Licensed under the Apache 2.0 license. See the LICENSE file in the project root for full license information.

namespace MartinCostello.AdventOfCode.Puzzles.Y2026;

/// <summary>
/// A class representing the puzzle for <c>https://adventofcode.com/2026/day/1</c>. This class cannot be inherited.
/// </summary>
[Puzzle(2026, 1, "Dusty Shed", RequiresData = true)]
public sealed class Day01 : Puzzle<int>
{
    /// <summary>
    /// Solves the puzzle.
    /// </summary>
    /// <param name="values">The values to solve the puzzle from.</param>
    /// <returns>
    /// The solution.
    /// </returns>
    public static int Solve(IReadOnlyList<string> values)
    {
        ArgumentNullException.ThrowIfNull(values);

        return values
            .CountBy((p) => p)
            .OrderByDescending((p) => p.Value)
            .Take(3)
            .Select((p) => p.Key)
            .Aggregate(1, (product, next) => product * Parse<int>(next));
    }

    /// <inheritdoc />
    protected override async Task<PuzzleResult> SolveCoreAsync(string[] args, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(args);

        var values = await ReadResourceAsLinesAsync(cancellationToken);

        Solution = Solve(values);

        if (Verbose)
        {
            Logger.WriteLine("The solution is {0}.", Solution);
        }

        return PuzzleResult.Create(Solution);
    }
}
