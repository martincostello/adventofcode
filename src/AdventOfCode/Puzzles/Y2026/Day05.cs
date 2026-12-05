// Copyright (c) Martin Costello, 2015. All rights reserved.
// Licensed under the Apache 2.0 license. See the LICENSE file in the project root for full license information.

namespace MartinCostello.AdventOfCode.Puzzles.Y2026;

/// <summary>
/// A class representing the puzzle for <c>https://adventofcode.com/2026/day/5</c>. This class cannot be inherited.
/// </summary>
[Puzzle(2026, 5, "Rhythmic Factory", RequiresData = true)]
public sealed class Day05 : Puzzle<int>
{
    /// <summary>
    /// Solves the puzzle.
    /// </summary>
    /// <param name="buttons">The button values to solve the puzzle from.</param>
    /// <returns>
    /// The solution.
    /// </returns>
    public static int Solve(string buttons)
    {
        ArgumentNullException.ThrowIfNull(buttons);

        string[] raw = buttons.Trim().Split(' ');

        var firsts = new List<Func<int, int>>();
        var transforms = new List<Func<int, int>>();

        foreach (string button in raw)
        {
            string text = button.TrimStart('[').TrimEnd(']');

            Func<int, int>? first = null;
            Func<int, int> transform;

            if (text.Length == 1 && char.IsDigit(text[0]))
            {
                transform = new DigitButton(Parse<int>(text)).Press;
                first = transform;
            }
            else if (text.Length == 2 && text[0] == '*' && char.IsDigit(text[1]))
            {
                transform = new MultiplyButton(Parse<int>(text[1].ToString(CultureInfo.InvariantCulture))).Press;
            }
            else if (text.Length == 2 && text[0] == '/' && char.IsDigit(text[1]))
            {
                transform = new DivideButton(Parse<int>(text[1].ToString(CultureInfo.InvariantCulture))).Press;
            }
            else if (text.Length == 4 && text[1..3] == "->" && char.IsDigit(text[0]) && char.IsDigit(text[3]))
            {
                transform = new SubstituteButton(text[0], text[3]).Press;

                if (text[0] is '0')
                {
                    first = transform;
                }
            }
            else if (text is "oct")
            {
                transform = OctalButton.Press;
            }
            else if (text is "bksp")
            {
                transform = static (value) => value / 10;
            }
            else
            {
                throw new PuzzleException($"Unknown button: {text}");
            }

            transforms.Add(transform);

            if (first is not null)
            {
                firsts.Add(first);
            }
        }

        var values = new HashSet<int>() { 0 };

        foreach (var first in firsts)
        {
            int value = first(0);
            values.Add(value);

            foreach (var permutation in Maths.GetCombinations(transforms, 2))
            {
                int next = value;

                foreach (var transform in permutation)
                {
                    next = transform(next);
                    values.Add(next);
                }
            }
        }

        return values.Sum();
    }

    /// <inheritdoc />
    protected override async Task<PuzzleResult> SolveCoreAsync(string[] args, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(args);

        string buttons = await ReadResourceAsStringAsync(cancellationToken);

        Solution = Solve(buttons);

        if (Verbose)
        {
            Logger.WriteLine("The sum of every number reachable in at most three button presses is {0}.", Solution);
        }

        return PuzzleResult.Create(Solution);
    }

    private static class OctalButton
    {
        public static int Press(int input) => Parse<int>(Convert.ToString(input, 8));
    }

    private sealed class DigitButton(int value)
    {
        public int Press(int input) => (input * 10) + value;
    }

    private sealed class DivideButton(int value)
    {
        public int Press(int input) => input / value;
    }

    private sealed class MultiplyButton(int value)
    {
        public int Press(int input) => input * value;
    }

    private sealed class SubstituteButton(char value, char replacement)
    {
        public char Value { get; } = value;

        public char Replacement { get; } = replacement;

        public int Press(int input) => Parse<int>(input.ToString(CultureInfo.InvariantCulture).Replace(Value, Replacement));
    }
}
