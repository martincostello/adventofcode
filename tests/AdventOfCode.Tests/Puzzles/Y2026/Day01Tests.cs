// Copyright (c) Martin Costello, 2015. All rights reserved.
// Licensed under the Apache 2.0 license. See the LICENSE file in the project root for full license information.

namespace MartinCostello.AdventOfCode.Puzzles.Y2026;

public sealed class Day01Tests(ITestOutputHelper outputHelper) : PuzzleTest(outputHelper)
{
    [Fact]
    public void Y2026_Day01_Solve_Returns_Correct_Value()
    {
        // Arrange
        string[] values =
        [
            "57",
            "57",
            "55",
            "57",
            "76",
            "78",
            "57",
            "45",
            "43",
            "78",
            "43",
            "76",
            "43",
            "78",
            "57",
            "45",
            "57",
            "76",
            "43",
            "43",
            "76",
        ];

        // Act
        (int actualMaximum, int actualMinimum) = Day01.Solve(values);

        // Assert
        actualMaximum.ShouldBe(186276);
        actualMinimum.ShouldBe(193050);
    }

    [Fact]
    public async Task Y2026_Day01_Solve_Returns_Correct_Solution()
    {
        // Act
        var puzzle = await SolvePuzzleAsync<Day01>();

        // Assert
        puzzle.ShouldNotBeNull();
        puzzle.Solution1.ShouldBe(225441216);
        puzzle.Solution2.ShouldBe(62025920);
    }
}
