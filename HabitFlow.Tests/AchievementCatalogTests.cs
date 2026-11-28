using HabitFlow.Core.Services;
using Xunit;

namespace HabitFlow.Tests;

public class AchievementCatalogTests
{
    private static string[] Earned(int checks, int habits, int bestStreak) =>
        AchievementCatalog.Earned(new AchievementStats(checks, habits, bestStreak))
            .OrderBy(k => k)
            .ToArray();

    [Fact]
    public void Catalog_KeysAreUnique()
    {
        var keys = AchievementCatalog.All.Select(a => a.Key).ToList();

        Assert.Equal(keys.Count, keys.Distinct().Count());
    }

    [Fact]
    public void NothingDone_NothingEarned()
    {
        Assert.Empty(Earned(0, 0, 0));
    }

    [Fact]
    public void FirstCheck_IsEarnedAfterOneMark()
    {
        Assert.Equal(new[] { "first_check" }, Earned(1, 1, 1));
    }

    [Fact]
    public void FiveHabits_UnlocksCollector()
    {
        Assert.Contains("habits_5", Earned(0, 5, 0));
        Assert.DoesNotContain("habits_5", Earned(0, 4, 0));
    }

    [Theory]
    [InlineData(2, false, false, false)]
    [InlineData(3, true, false, false)]
    [InlineData(7, true, true, false)]
    [InlineData(30, true, true, true)]
    public void Streaks_UnlockAtThresholds(int best, bool s3, bool s7, bool s30)
    {
        var earned = Earned(1, 1, best);

        Assert.Equal(s3, earned.Contains("streak_3"));
        Assert.Equal(s7, earned.Contains("streak_7"));
        Assert.Equal(s30, earned.Contains("streak_30"));
    }

    [Fact]
    public void FiftyChecks_UnlocksHalfHundred()
    {
        Assert.Contains("checks_50", Earned(50, 1, 1));
        Assert.DoesNotContain("checks_50", Earned(49, 1, 1));
    }

    [Fact]
    public void EverythingDone_EarnsAllAchievements()
    {
        Assert.Equal(AchievementCatalog.All.Count, Earned(50, 5, 30).Length);
    }
}