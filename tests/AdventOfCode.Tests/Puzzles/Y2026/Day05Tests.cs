// Copyright (c) Martin Costello, 2015. All rights reserved.
// Licensed under the Apache 2.0 license. See the LICENSE file in the project root for full license information.

namespace MartinCostello.AdventOfCode.Puzzles.Y2026;

public sealed class Day05Tests(ITestOutputHelper outputHelper) : PuzzleTest(outputHelper)
{
    [Theory]
    [InlineData(3, 4268)]
    [InlineData(int.MaxValue, 35332647)]
    public void Y2026_Day05_Solve_Returns_Correct_Value(int maxPresses, int expected)
    {
        // Arrange
        string buttons = "[9] [*9] [/2] [1->9] [oct] [bksp]";

        // Act
        int actual = Day05.Solve(buttons, maxPresses);

        // Assert
        actual.ShouldBe(expected);
    }

    [Fact]
    public async Task Y2026_Day05_Solve_Returns_Correct_Solution()
    {
        // Act
        var puzzle = await SolvePuzzleAsync<Day05>();

        // Assert
        puzzle.ShouldNotBeNull();
        puzzle.Solution1.ShouldBe(21660);
        puzzle.Solution2.ShouldBe(41762945);
    }
}
