using HabitFlow.Core.Models;
using HabitFlow.Core.Services;
using Xunit;

namespace HabitFlow.Tests;

public class CsvExporterTests
{
    private static string[] Lines(string csv) =>
        csv.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);

    [Fact]
    public void Build_NoHabits_ContainsOnlyHeader()
    {
        var lines = Lines(CsvExporter.Build(Array.Empty<Habit>()));

        Assert.Single(lines);
        Assert.Equal("Привычка;Расписание;Дата", lines[0]);
    }

    [Fact]
    public void Build_WritesOneRowPerMark_SortedByDate()
    {
        var habit = new Habit
        {
            Name = "Зарядка",
            Days = WeekDays.Monday | WeekDays.Wednesday | WeekDays.Friday,
            Logs =
            {
                new HabitLog { Date = new DateOnly(2026, 10, 14) },
                new HabitLog { Date = new DateOnly(2026, 10, 12) },
            }
        };

        var lines = Lines(CsvExporter.Build(new[] { habit }));

        Assert.Equal(3, lines.Length);
        Assert.Equal("Зарядка;Пн, Ср, Пт;2026-10-12", lines[1]);
        Assert.Equal("Зарядка;Пн, Ср, Пт;2026-10-14", lines[2]);
    }

    [Fact]
    public void Build_HabitWithoutMarks_GetsRowWithEmptyDate()
    {
        var habit = new Habit { Name = "Чтение", Days = WeekDays.All };

        var lines = Lines(CsvExporter.Build(new[] { habit }));

        Assert.Equal(2, lines.Length);
        Assert.Equal("Чтение;Каждый день;", lines[1]);
    }

    [Fact]
    public void Escape_PlainText_IsUnchanged()
    {
        Assert.Equal("Чтение", CsvExporter.Escape("Чтение"));
    }

    [Fact]
    public void Escape_Separator_WrapsInQuotes()
    {
        Assert.Equal("\"Читать; 20 минут\"", CsvExporter.Escape("Читать; 20 минут"));
    }

    [Fact]
    public void Escape_Quotes_AreDoubled()
    {
        Assert.Equal("\"Say \"\"hi\"\"\"", CsvExporter.Escape("Say \"hi\""));
    }
}