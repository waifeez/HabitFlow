using HabitFlow.Core.Models;
using HabitFlow.Core.Services;
using Xunit;

namespace HabitFlow.Tests;

public class StatisticsCalculatorTests
{
    // 2026-10-14 – среда
    private static readonly DateOnly Wed = new(2026, 10, 14);

    private static DateOnly Day(int offset) => Wed.AddDays(offset);

    [Fact]
    public void CountsByDay_SumsMarksOfAllHabits()
    {
        var habits = new[]
        {
            new HabitStatsInput(WeekDays.All, Day(-5), new[] { Day(0), Day(-1) }),
            new HabitStatsInput(WeekDays.All, Day(-5), new[] { Day(0) }),
        };

        var counts = StatisticsCalculator.CountsByDay(habits);

        Assert.Equal(2, counts.Count);
        Assert.Equal(2, counts[Day(0)]);
        Assert.Equal(1, counts[Day(-1)]);
    }

    [Fact]
    public void LongestStreak_Daily_ReturnsLongestRun()
    {
        var dates = new[] { Day(-9), Day(-8), Day(-7), Day(-5), Day(-4) };

        Assert.Equal(3, StatisticsCalculator.LongestStreak(dates, WeekDays.All));
    }

    [Fact]
    public void LongestStreak_Scheduled_SkipsNonScheduledDays()
    {
        // пн, ср, пт: отмечены понедельник 5 октября, среда 7 и пятница 9
        var monday = new DateOnly(2026, 10, 5);
        var dates = new[] { monday, monday.AddDays(2), monday.AddDays(4) };
        var mask = WeekDays.Monday | WeekDays.Wednesday | WeekDays.Friday;

        Assert.Equal(3, StatisticsCalculator.LongestStreak(dates, mask));
    }

    [Fact]
    public void LongestStreak_NoDatesOrEmptySchedule_ReturnsZero()
    {
        Assert.Equal(0, StatisticsCalculator.LongestStreak(Array.Empty<DateOnly>(), WeekDays.All));
        Assert.Equal(0, StatisticsCalculator.LongestStreak(new[] { Day(0) }, 0));
    }

    [Fact]
    public void CompletionPercent_NoHabits_ReturnsZero()
    {
        Assert.Equal(0, StatisticsCalculator.CompletionPercent(Array.Empty<HabitStatsInput>(), Day(0)));
    }

    [Fact]
    public void CompletionPercent_AllDone_Returns100()
    {
        var habits = new[] { new HabitStatsInput(WeekDays.All, Day(-1), new[] { Day(-1), Day(0) }) };

        Assert.Equal(100, StatisticsCalculator.CompletionPercent(habits, Day(0)));
    }

    [Fact]
    public void CompletionPercent_TodayNotMarkedYet_IsNotCountedAsMiss()
    {
        var habits = new[] { new HabitStatsInput(WeekDays.All, Day(-1), new[] { Day(-1) }) };

        Assert.Equal(100, StatisticsCalculator.CompletionPercent(habits, Day(0)));
    }

    [Fact]
    public void CompletionPercent_MissedDays_AreCounted()
    {
        // создана 2 дня назад; выполнена только сегодня: 1 из 3
        var habits = new[] { new HabitStatsInput(WeekDays.All, Day(-2), new[] { Day(0) }) };

        Assert.Equal(33, StatisticsCalculator.CompletionPercent(habits, Day(0)));
    }

    [Fact]
    public void CompletionPercent_DaysBeforeCreation_AreIgnored()
    {
        var habits = new[] { new HabitStatsInput(WeekDays.All, Day(0), new[] { Day(0) }) };

        Assert.Equal(100, StatisticsCalculator.CompletionPercent(habits, Day(0)));
    }
}