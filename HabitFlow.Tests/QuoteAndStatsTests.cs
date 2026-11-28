using HabitFlow.Core.Services;
using Xunit;

namespace HabitFlow.Tests;

public class QuoteAndStatsTests
{
    [Fact]
    public void Quote_IsStableWithinTheSameDay()
    {
        var date = new DateOnly(2026, 10, 14);

        Assert.Equal(QuoteProvider.ForDate(date), QuoteProvider.ForDate(date));
        Assert.False(string.IsNullOrWhiteSpace(QuoteProvider.ForDate(date)));
    }

    [Fact]
    public void Quote_ChangesFromDayToDay()
    {
        var start = new DateOnly(2026, 10, 14);

        var distinct = Enumerable.Range(0, 12)
            .Select(i => QuoteProvider.ForDate(start.AddDays(i)))
            .Distinct()
            .Count();

        Assert.Equal(12, distinct);
    }

    [Fact]
    public void MostActiveWeekday_NoMarks_ReturnsNull()
    {
        Assert.Null(StatisticsCalculator.MostActiveWeekday(new Dictionary<DateOnly, int>()));
    }

    [Fact]
    public void MostActiveWeekday_PicksWeekdayWithMostMarks()
    {
        // 12 октября 2026 – понедельник, 14 – среда
        var counts = new Dictionary<DateOnly, int>
        {
            [new DateOnly(2026, 10, 12)] = 1,
            [new DateOnly(2026, 10, 14)] = 3,
        };

        Assert.Equal(2, StatisticsCalculator.MostActiveWeekday(counts));
    }

    [Fact]
    public void MostActiveWeekday_SumsAcrossWeeks()
    {
        // два понедельника по 1 отметке против одной среды
        var counts = new Dictionary<DateOnly, int>
        {
            [new DateOnly(2026, 10, 12)] = 1,
            [new DateOnly(2026, 10, 19)] = 1,
            [new DateOnly(2026, 10, 14)] = 1,
        };

        Assert.Equal(0, StatisticsCalculator.MostActiveWeekday(counts));
    }
}