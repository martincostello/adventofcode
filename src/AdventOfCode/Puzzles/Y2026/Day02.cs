// Copyright (c) Martin Costello, 2015. All rights reserved.
// Licensed under the Apache 2.0 license. See the LICENSE file in the project root for full license information.

namespace MartinCostello.AdventOfCode.Puzzles.Y2026;

/// <summary>
/// A class representing the puzzle for <c>https://adventofcode.com/2026/day/2</c>. This class cannot be inherited.
/// </summary>
[Puzzle(2026, 2, "Fulminating Farmland", RequiresData = true)]
public sealed class Day02 : Puzzle<int, int>
{
    /// <summary>
    /// Solves the puzzle.
    /// </summary>
    /// <param name="program">The program to solve the puzzle from.</param>
    /// <param name="maximize">Whether to rearrange the program to maximize the distance travelled.</param>
    /// <returns>
    /// The solution.
    /// </returns>
    public static int Solve(ReadOnlySpan<char> program, bool maximize)
    {
        const string Waypoints = "roygbv";

        if (maximize)
        {
            program = program
                .ToArray()
                .OrderByDescending((c) => Delta(Waypoints[0], c))
                .ToArray();
        }

        int distance = 0;

        for (int i = 0; i < program.Length; i++)
        {
            char current = Waypoints[distance % Waypoints.Length];
            char next = program[i];

            int delta = Delta(current, next);

            if (delta < 0)
            {
                break;
            }

            distance += delta;
        }

        return distance;

        static int Delta(char current, char next)
        {
            int delta = 0;

            if (current != next)
            {
                int destination = Waypoints.IndexOf(next, StringComparison.Ordinal);

                if (destination < 0)
                {
                    return -1;
                }

                delta = destination - Waypoints.IndexOf(current, StringComparison.Ordinal);
            }

            if (delta < 1)
            {
                delta += Waypoints.Length;
            }

            return delta;
        }
    }

    /// <inheritdoc />
    protected override async Task<PuzzleResult> SolveCoreAsync(string[] args, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(args);

        string program = await ReadResourceAsStringAsync(cancellationToken);

        Solution1 = Solve(program, maximize: false);
        Solution2 = Solve(program, maximize: true);

        if (Verbose)
        {
            Logger.WriteLine("The program causes the robot to travel a distance of {0}.", Solution1);
            Logger.WriteLine("The program causes the robot to travel a distance of {0} when maximizing.", Solution2);
        }

        return PuzzleResult.Create(Solution1, Solution2);
    }
}
