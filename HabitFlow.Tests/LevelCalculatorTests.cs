using HabitFlow.Core.Services;
using Xunit;

namespace HabitFlow.Tests;

public class LevelCalculatorTests
{
    [Theory]
    [InlineData(0, 0, 1, 0)]
    [InlineData(9, 90, 1, 90)]
    [InlineData(10, 100, 2, 0)]
    [InlineData(25, 250, 3, 50)]
    [InlineData(100, 1000, 11, 0)]
    public void CalculatesXpAndLevel(int checks, int expectedXp, int expectedLevel, int expectedIntoLevel)
    {
        var xp = LevelCalculator.Xp(checks);

        Assert.Equal(expectedXp, xp);
        Assert.Equal(expectedLevel, LevelCalculator.Level(xp));
        Assert.Equal(expectedIntoLevel, LevelCalculator.XpIntoLevel(xp));
    }

    [Fact]
    public void Constants_HaveExpectedValues()
    {
        Assert.Equal(10, LevelCalculator.XpPerCheck);
        Assert.Equal(100, LevelCalculator.XpPerLevel);
    }
}