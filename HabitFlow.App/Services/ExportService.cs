using System.IO;
using System.Text;
using HabitFlow.Core.Services;
using HabitFlow.Data;

namespace HabitFlow.App.Services;

public static class ExportService
{
    // Возвращает число экспортированных отметок
    public static async Task<int> ExportCsvAsync(string path)
    {
        var habits = await new HabitRepository().GetAllAsync();
        var csv = CsvExporter.Build(habits);

        // UTF-8 с BOM, чтобы Excel правильно показал кириллицу
        await File.WriteAllTextAsync(path, csv, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));

        return habits.Sum(h => h.Logs.Count);
    }
}