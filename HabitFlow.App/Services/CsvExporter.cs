using System.Text;
using HabitFlow.Core.Models;

namespace HabitFlow.Core.Services;

public static class CsvExporter
{
    public const string Separator = ";";

    // Одна строка = одна отметка. Привычка без отметок выводится строкой с пустой датой.
    public static string Build(IEnumerable<Habit> habits)
    {
        var rows = new List<(Habit Habit, DateOnly? Date)>();
        foreach (var h in habits)
        {
            if (h.Logs.Count == 0)
                rows.Add((h, null));
            else
                foreach (var l in h.Logs)
                    rows.Add((h, l.Date));
        }

        var sb = new StringBuilder();
        sb.AppendLine(string.Join(Separator, "Привычка", "Расписание", "Дата"));

        foreach (var (habit, date) in rows.OrderBy(r => r.Date).ThenBy(r => r.Habit.Name))
        {
            sb.AppendLine(string.Join(Separator,
                Escape(habit.Name),
                Escape(WeekDays.ToText(habit.Days)),
                date?.ToString("yyyy-MM-dd") ?? string.Empty));
        }

        return sb.ToString();
    }

    // Значения с разделителем, кавычками или переносом строки берутся в кавычки
    public static string Escape(string value)
    {
        if (value.IndexOfAny(new[] { ';', '"', '\n', '\r' }) < 0) return value;
        return "\"" + value.Replace("\"", "\"\"") + "\"";
    }
}