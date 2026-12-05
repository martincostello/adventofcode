// Copyright (c) Martin Costello, 2015. All rights reserved.
// Licensed under the Apache 2.0 license. See the LICENSE file in the project root for full license information.

namespace MartinCostello.AdventOfCode.Puzzles.Y2026;

/// <summary>
/// A class representing the puzzle for <c>https://adventofcode.com/2026/day/5</c>. This class cannot be inherited.
/// </summary>
[Puzzle(2026, 5, "Rhythmic Factory", RequiresData = true)]
public sealed class Day05 : Puzzle<int, int>
{
    /// <summary>
    /// Solves the puzzle.
    /// </summary>
    /// <param name="buttons">The button values to solve the puzzle from.</param>
    /// <param name="maxPresses">The maximum number of button presses.</param>
    /// <returns>
    /// The solution.
    /// </returns>
    public static int Solve(string buttons, int maxPresses)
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
        var queue = new Queue<(int Value, int Presses)>();
        queue.Enqueue((0, 0));

        while (queue.TryDequeue(out var state))
        {
            if (state.Presses >= maxPresses)
            {
                continue;
            }

            var buttonsToTry = state.Presses == 0 ? firsts : transforms;

            foreach (var transform in buttonsToTry)
            {
                int next = transform(state.Value);

                if (next != state.Value && values.Add(next))
                {
                    queue.Enqueue((next, state.Presses + 1));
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

        Solution1 = Solve(buttons, maxPresses: 3);
        Solution2 = Solve(buttons, maxPresses: int.MaxValue);

        if (Verbose)
        {
            Logger.WriteLine("The sum of every number reachable in at most three button presses is {0}.", Solution1);
            Logger.WriteLine("The sum of every number reachable with any number of button presses is {0}.", Solution2);
        }

        return PuzzleResult.Create(Solution1, Solution2);
    }

    private static int Safety(int before, int after) => after > 9999 ? before : after;

    private static class OctalButton
    {
        public static int Press(int input) => Safety(input, Parse<int>(Convert.ToString(input, 8)));
    }

    private sealed class DigitButton(int value)
    {
        public int Press(int input) => Safety(input, (input * 10) + value);
    }

    private sealed class DivideButton(int value)
    {
        public int Press(int input) => Safety(input, input / value);
    }

    private sealed class MultiplyButton(int value)
    {
        public int Press(int input) => Safety(input, input * value);
    }

    private sealed class SubstituteButton(char value, char replacement)
    {
        public char Value { get; } = value;

        public char Replacement { get; } = replacement;

        public int Press(int input) => Safety(input, Parse<int>(input.ToString(CultureInfo.InvariantCulture).Replace(Value, Replacement)));
    }
}
