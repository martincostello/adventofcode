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

        if (allowRotation)
        {
            // TODO Implement rotation through 90 degrees and check for squares
            // in all orientations for a given length of the square's sides.
            return Unsolved;
        }
        else
        {
            for (int y = 0; y < values.Count; y++)
            {
                string top = values[y];

                for (int x = 0; x < top.Length; x++)
                {
                    if (top[x] is Tree)
                    {
                        int limit = Math.Max(0, Math.Min(top.Length - x, values.Count - y));

                        for (int delta = 1; delta < limit; delta++)
                        {
                            if (top[x + delta] is Tree)
                            {
                                string bottom = values[y + delta];

                                if (bottom[x] is Tree && bottom[x + delta] is Tree)
                                {
                                    squares++;
                                }
                            }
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
