using System.IO;
using Microsoft.Win32;

namespace HabitFlow.App.Services;

// Автозапуск: запись в разделе реестра текущего пользователя, права администратора не нужны
public static class AutostartService
{
    private const string KeyPath = @"Software\Microsoft\Windows\CurrentVersion\Run";
    private const string ValueName = "HabitFlow";

    // Аргумент, с которым приложение стартует вместе с Windows: сразу в трей, без окна
    public const string MinimizedArg = "--minimized";

    public static bool IsEnabled()
    {
        using var key = Registry.CurrentUser.OpenSubKey(KeyPath);
        return key?.GetValue(ValueName) is string;
    }

    public static void SetEnabled(bool enabled)
    {
        using var key = Registry.CurrentUser.OpenSubKey(KeyPath, writable: true)
                        ?? Registry.CurrentUser.CreateSubKey(KeyPath);

        if (enabled)
        {
            var exe = GetExePath();
            if (exe is null) return;
            key.SetValue(ValueName, $"\"{exe}\" {MinimizedArg}");
        }
        else
        {
            key.DeleteValue(ValueName, throwOnMissingValue: false);
        }
    }

    private static string? GetExePath()
    {
        var path = Environment.ProcessPath;

        // при запуске через "dotnet run" процесс может быть dotnet.exe, тогда берём .exe приложения
        if (path is null || Path.GetFileNameWithoutExtension(path).Equals("dotnet", StringComparison.OrdinalIgnoreCase))
        {
            var dll = System.Reflection.Assembly.GetEntryAssembly()?.Location;
            if (string.IsNullOrEmpty(dll)) return null;
            path = Path.ChangeExtension(dll, ".exe");
        }

        return File.Exists(path) ? path : null;
    }
}