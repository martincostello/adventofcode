// Copyright (c) Martin Costello, 2015. All rights reserved.
// Licensed under the Apache 2.0 license. See the LICENSE file in the project root for full license information.

namespace MartinCostello.AdventOfCode.Puzzles.Y2026;

public sealed class Day05Tests(ITestOutputHelper outputHelper) : PuzzleTest(outputHelper)
{
    [Fact]
    public void Y2026_Day05_Solve_Returns_Correct_Value()
    {
        // Arrange
        string buttons = "[9] [*9] [/2] [1->9] [oct] [bksp]";

        // Act
        int actual = Day05.Solve(buttons);

        // Assert
        actual.ShouldBe(4268);
    }

    [Fact]
    public async Task Y2026_Day05_Solve_Returns_Correct_Solution()
    {
        // Act
        var puzzle = await SolvePuzzleAsync<Day05>();

        // Assert
        puzzle.ShouldNotBeNull();
        puzzle.Solution.ShouldBe(21660);
    }
}
