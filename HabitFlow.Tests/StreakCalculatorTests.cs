using HabitFlow.Core.Models;
using HabitFlow.Core.Services;
using Xunit;

namespace HabitFlow.Tests;

public class StreakCalculatorTests
{
    // 2026-10-14 – среда. Day(-2) – понедельник, Day(2) – пятница, Day(3) – суббота.
    private static readonly DateOnly Wed = new(2026, 10, 14);

    private static DateOnly Day(int offset) => Wed.AddDays(offset);

    private const int MonWedFri = WeekDays.Monday | WeekDays.Wednesday | WeekDays.Friday;

    [Fact]
    public void NoMarks_ReturnsZero()
    {
        var result = StreakCalculator.Current(Array.Empty<DateOnly>(), Day(0));

        Assert.Equal(0, result);
    }

    [Fact]
    public void Daily_TodayMarked_CountsConsecutiveDays()
    {
        var marks = new[] { Day(0), Day(-1), Day(-2) };

        Assert.Equal(3, StreakCalculator.Current(marks, Day(0)));
    }

    [Fact]
    public void Daily_OnlyToday_ReturnsOne()
    {
        Assert.Equal(1, StreakCalculator.Current(new[] { Day(0) }, Day(0)));
    }

    [Fact]
    public void Daily_TodayNotMarkedYet_StreakIsNotBroken()
    {
        var marks = new[] { Day(-1), Day(-2) };

        Assert.Equal(2, StreakCalculator.Current(marks, Day(0)));
    }

    [Fact]
    public void Daily_YesterdayMissed_ReturnsZero()
    {
        var marks = new[] { Day(-2), Day(-3) };

        Assert.Equal(0, StreakCalculator.Current(marks, Day(0)));
    }

    [Fact]
    public void Daily_GapInTheMiddle_StopsAtGap()
    {
        // отмечены среда, вторник и воскресенье; понедельник пропущен
        var marks = new[] { Day(0), Day(-1), Day(-3) };

        Assert.Equal(2, StreakCalculator.Current(marks, Day(0)));
    }

    [Fact]
    public void Scheduled_NonScheduledDaysDoNotBreakStreak()
    {
        // пн, ср, пт; сегодня четверг; отмечены пн и ср
        var marks = new[] { Day(-2), Day(0) };

        Assert.Equal(2, StreakCalculator.Current(marks, Day(1), MonWedFri));
    }

    [Fact]
    public void Scheduled_MissedScheduledDay_ResetsStreak()
    {
        // пн, ср, пт; сегодня суббота; пятница пропущена
        var marks = new[] { Day(-2), Day(0) };

        Assert.Equal(0, StreakCalculator.Current(marks, Day(3), MonWedFri));
    }

    [Fact]
    public void Scheduled_TodayIsScheduledButNotMarked_DoesNotBreak()
    {
        // пн, ср, пт; сегодня среда, не отмечена; отмечены пн и прошлая пятница
        var marks = new[] { Day(-2), Day(-5) };

        Assert.Equal(2, StreakCalculator.Current(marks, Day(0), MonWedFri));
    }

    [Fact]
    public void EmptySchedule_ReturnsZero()
    {
        Assert.Equal(0, StreakCalculator.Current(new[] { Day(0) }, Day(0), 0));
    }
}