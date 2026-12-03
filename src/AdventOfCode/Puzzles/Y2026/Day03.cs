// Copyright (c) Martin Costello, 2015. All rights reserved.
// Licensed under the Apache 2.0 license. See the LICENSE file in the project root for full license information.

namespace MartinCostello.AdventOfCode.Puzzles.Y2026;

/// <summary>
/// A class representing the puzzle for <c>https://adventofcode.com/2026/day/3</c>. This class cannot be inherited.
/// </summary>
[Puzzle(2026, 3, "Foggy Forest", RequiresData = true)]
public sealed class Day03 : Puzzle<int>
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
        const char Tree = '#';

        ArgumentNullException.ThrowIfNull(values);

        int squares = 0;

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

        return squares;
    }

    /// <inheritdoc />
    protected override async Task<PuzzleResult> SolveCoreAsync(string[] args, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(args);

        var values = await ReadResourceAsLinesAsync(cancellationToken);

        Solution = Solve(values);

        if (Verbose)
        {
            Logger.WriteLine("The map contains {0} square(s).", Solution);
        }

        return PuzzleResult.Create(Solution);
    }
}
