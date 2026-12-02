// Copyright (c) Martin Costello, 2015. All rights reserved.
// Licensed under the Apache 2.0 license. See the LICENSE file in the project root for full license information.

namespace MartinCostello.AdventOfCode.Puzzles.Y2026;

public sealed class Day02Tests(ITestOutputHelper outputHelper) : PuzzleTest(outputHelper)
{
    [Theory]
    [InlineData("obbvb", false, 16)]
    [InlineData("roygbv", false, 11)]
    [InlineData("vbgyor", false, 30)]
    [InlineData("vvvvvv", false, 35)]
    [InlineData("rybryb", true, 32)]
    [InlineData("vrvbvg", true, 33)]
    [InlineData("groovyyoyo", true, 55)]
    [InlineData("roygbvroygbvroygbv", true, 103)]
    public void Y2026_Day02_Solve_Returns_Correct_Value(string program, bool maximize, int expected)
    {
        // Act
        int actual = Day02.Solve(program, maximize);

        // Assert
        actual.ShouldBe(expected);
    }

    [Fact]
    public async Task Y2026_Day02_Solve_Returns_Correct_Solution()
    {
        // Act
        var puzzle = await SolvePuzzleAsync<Day02>();

        // Assert
        puzzle.ShouldNotBeNull();
        puzzle.Solution1.ShouldBe(3604);
        puzzle.Solution2.ShouldBe(5965);
    }
}
