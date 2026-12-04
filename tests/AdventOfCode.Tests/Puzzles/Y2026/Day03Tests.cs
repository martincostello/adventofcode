// Copyright (c) Martin Costello, 2015. All rights reserved.
// Licensed under the Apache 2.0 license. See the LICENSE file in the project root for full license information.

namespace MartinCostello.AdventOfCode.Puzzles.Y2026;

public sealed class Day03Tests(ITestOutputHelper outputHelper) : PuzzleTest(outputHelper)
{
    [Theory]
    [InlineData(new string[] { "_" }, false, 0)]
    [InlineData(new string[] { "#...#", ".....", ".....", ".....", "#...#" }, false, 1)]
    [InlineData(new string[] { ".#..#", ".....", ".....", ".#..#", "....." }, false, 1)]
    [InlineData(new string[] { ".....", ".....", ".##..", ".##..", "....." }, false, 1)]
    [InlineData(new string[] { "#.###", ".##.#", "##.##", ".#.#.", ".##.#" }, false, 1)]
    [InlineData(new string[] { "#..#", ".##.", ".##.", "#..#" }, false, 2)]
    [InlineData(new string[] { "#...#", ".....", "..#.#", ".....", "#.#.#" }, false, 2)]
    [InlineData(new string[] { "#...#..", ".......", "..#...#", ".......", "#...#..", ".......", "..#...#" }, false, 2)]
    [InlineData(new string[] { ".##..", ".##.#", ".....", "#.##.", "..##." }, false, 2)]
    [InlineData(new string[] { "#.#.#", ".....", "#.#.#", ".....", "#.#.#" }, false, 5)]
    [InlineData(new string[] { "#####", "#####", "#####", "#####", "#####" }, false, 30)]
    [InlineData(new string[] { "#...#", ".....", ".....", ".....", "#...#" }, true, 1)]
    [InlineData(new string[] { ".#...", "....#", ".....", "#....", "...#." }, true, 1)]
    [InlineData(new string[] { "..#..", ".....", "#...#", ".....", "..#.." }, true, 1)]
    [InlineData(new string[] { "....#..", ".......", "#......", ".......", "......#", ".......", "..#...." }, true, 1)]
    [InlineData(new string[] { "#..#..#", ".......", ".......", "#..#..#", ".......", ".......", "#..#..#" }, true, 6)]
    [InlineData(new string[] { "..#....", "....#..", ".#....#", "...#...", "#....#.", "..#....", "....#.." }, true, 6)]
    [InlineData(new string[] { "#.###", ".##.#", "##.##", ".#.#.", ".##.#" }, true, 5)]
    [InlineData(new string[] { "#######", "#######", "#######", "#######", "#######", "#######", "#######" }, true, 196)]
    public void Y2026_Day03_Solve_Returns_Correct_Value(string[] map, bool allowRotation, int expected)
    {
        Assert.SkipWhen(allowRotation, "Part 2 is not yet implemented.");

        // Act
        int actual = Day03.Solve(map, allowRotation);

        // Assert
        actual.ShouldBe(expected);
    }

    [Fact]
    public async Task Y2026_Day03_Solve_Returns_Correct_Solution()
    {
        // Act
        var puzzle = await SolvePuzzleAsync<Day03>();

        // Assert
        puzzle.ShouldNotBeNull();
        puzzle.Solution1.ShouldBe(318);
        puzzle.Solution2.ShouldBe(Puzzle.Unsolved);
    }
}
