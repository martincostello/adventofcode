// Copyright (c) Martin Costello, 2015. All rights reserved.
// Licensed under the Apache 2.0 license. See the LICENSE file in the project root for full license information.

namespace MartinCostello.AdventOfCode.Puzzles.Y2026;

/// <summary>
/// A class representing the puzzle for <c>https://adventofcode.com/2026/day/3</c>. This class cannot be inherited.
/// </summary>
[Puzzle(2026, 3, "Foggy Forest", RequiresData = true, Unsolved = true)]
public sealed class Day03 : Puzzle<int, int>
{
    /// <summary>
    /// Solves the puzzle.
    /// </summary>
    /// <param name="values">The values to solve the puzzle from.</param>
    /// <param name="allowRotation">Whether to allow rotation of the squares.</param>
    /// <returns>
    /// The solution.
    /// </returns>
    public static int Solve(IReadOnlyList<string> values, bool allowRotation)
    {
        const char Tree = '#';

        ArgumentNullException.ThrowIfNull(values);

        int squares = 0;

        bool IsTree(int x, int y) =>
            y >= 0 && y < values.Count &&
            x >= 0 && x < values[y].Length &&
            values[y][x] is Tree;

        for (int y = 0; y < values.Count; y++)
        {
            for (int x = 0; x < values[y].Length; x++)
            {
                if (values[y][x] is not Tree)
                {
                    continue;
                }

                for (int delta = 1; delta < values.Count - y; delta++)
                {
                    int rotationCount = allowRotation ? delta : 1;

                    for (int b = 0; b < rotationCount; b++)
                    {
                        int a = delta - b;

                        if (IsTree(x + a, y + b) &&
                            IsTree(x - b, y + a) &&
                            IsTree(x + a - b, y + delta))
                        {
                            squares++;
                        }
                    }
                }
            }
        }

        return squares;
    }

    /// <inheritdoc />
    protected override async Task<PuzzleResult> SolveCoreAsync(string[] args, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(args);

        var values = await ReadResourceAsLinesAsync(cancellationToken);

        Solution1 = Solve(values, allowRotation: false);
        Solution2 = Solve(values, allowRotation: true);

        if (Verbose)
        {
            Logger.WriteLine("The map contains {0} square(s).", Solution1);
            Logger.WriteLine("The map contains {0} square(s) allowing rotation.", Solution2);
        }

        return PuzzleResult.Create(Solution1, Solution2);
    }
}
