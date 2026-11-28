using System.IO;
using System.Text.Json;

namespace HabitFlow.App.Services;

public class AppSettings
{
    public bool ReminderEnabled { get; set; } = true;
    public int ReminderHour { get; set; } = 20;
    public int ReminderMinute { get; set; } = 0;
    public bool DarkTheme { get; set; } = false;
}

// Настройки хранятся в %LocalAppData%\HabitFlow\settings.json
public static class SettingsStore
{
    private static string FilePath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "HabitFlow", "settings.json");

    public static AppSettings Load()
    {
        try
        {
            if (File.Exists(FilePath))
                return JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(FilePath)) ?? new AppSettings();
        }
        catch (Exception)
        {
            // повреждённый файл настроек не должен ломать запуск: берём значения по умолчанию
        }

        return new AppSettings();
    }

    public static void Save(AppSettings settings)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
        File.WriteAllText(FilePath, JsonSerializer.Serialize(settings, new JsonSerializerOptions { WriteIndented = true }));
    }
}