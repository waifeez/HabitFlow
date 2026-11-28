using HabitFlow.Core.Models;
using Xunit;

namespace HabitFlow.Tests;

public class WeekDaysTests
{
    // 12 октября 2026 – понедельник, 18 октября – воскресенье
    [Theory]
    [InlineData(12, WeekDays.Monday)]
    [InlineData(13, WeekDays.Tuesday)]
    [InlineData(14, WeekDays.Wednesday)]
    [InlineData(15, WeekDays.Thursday)]
    [InlineData(16, WeekDays.Friday)]
    [InlineData(17, WeekDays.Saturday)]
    [InlineData(18, WeekDays.Sunday)]
    public void FromDate_ReturnsBitOfDayOfWeek(int dayOfOctober, int expected)
    {
        var date = new DateOnly(2026, 10, dayOfOctober);

        Assert.Equal(expected, WeekDays.FromDate(date));
    }

    [Fact]
    public void All_IsSumOfAllDays()
    {
        var sum = WeekDays.Monday | WeekDays.Tuesday | WeekDays.Wednesday | WeekDays.Thursday
                  | WeekDays.Friday | WeekDays.Saturday | WeekDays.Sunday;

        Assert.Equal(WeekDays.All, sum);
        Assert.Equal(127, WeekDays.All);
    }

    [Fact]
    public void IsScheduled_ChecksMask()
    {
        var wednesday = new DateOnly(2026, 10, 14);
        var thursday = new DateOnly(2026, 10, 15);
        var mask = WeekDays.Monday | WeekDays.Wednesday;

        Assert.True(WeekDays.IsScheduled(mask, wednesday));
        Assert.False(WeekDays.IsScheduled(mask, thursday));
    }

    [Fact]
    public void IsScheduled_AllDays_IsAlwaysTrue()
    {
        for (var i = 0; i < 14; i++)
            Assert.True(WeekDays.IsScheduled(WeekDays.All, new DateOnly(2026, 10, 12).AddDays(i)));
    }

    [Fact]
    public void IsScheduled_EmptyMask_IsAlwaysFalse()
    {
        Assert.False(WeekDays.IsScheduled(0, new DateOnly(2026, 10, 14)));
    }

    [Theory]
    [InlineData(WeekDays.All, "Каждый день")]
    [InlineData(WeekDays.Monday, "Пн")]
    [InlineData(WeekDays.Monday | WeekDays.Wednesday | WeekDays.Friday, "Пн, Ср, Пт")]
    [InlineData(WeekDays.Saturday | WeekDays.Sunday, "Сб, Вс")]
    public void ToText_FormatsSchedule(int mask, string expected)
    {
        Assert.Equal(expected, WeekDays.ToText(mask));
    }
}