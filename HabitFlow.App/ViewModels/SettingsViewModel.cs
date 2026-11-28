using CommunityToolkit.Mvvm.ComponentModel;
using HabitFlow.App.Services;

namespace HabitFlow.App.ViewModels;

public partial class SettingsViewModel : ObservableObject
{
    private readonly AppSettings _settings;

    public int[] Hours { get; } = Enumerable.Range(0, 24).ToArray();
    public int[] Minutes { get; } = Enumerable.Range(0, 12).Select(i => i * 5).ToArray();

    [ObservableProperty] private bool reminderEnabled;
    [ObservableProperty] private int reminderHour;
    [ObservableProperty] private int reminderMinute;
    [ObservableProperty] private bool autostartEnabled;
    [ObservableProperty] private bool darkTheme;

    public SettingsViewModel(AppSettings settings)
    {
        _settings = settings;
        reminderEnabled = settings.ReminderEnabled;
        reminderHour = settings.ReminderHour;
        reminderMinute = settings.ReminderMinute;
        autostartEnabled = AutostartService.IsEnabled();
        darkTheme = settings.DarkTheme;
    }

    partial void OnReminderEnabledChanged(bool value)
    {
        _settings.ReminderEnabled = value;
        SettingsStore.Save(_settings);
    }

    partial void OnReminderHourChanged(int value)
    {
        _settings.ReminderHour = value;
        SettingsStore.Save(_settings);
    }

    partial void OnReminderMinuteChanged(int value)
    {
        _settings.ReminderMinute = value;
        SettingsStore.Save(_settings);
    }

    partial void OnAutostartEnabledChanged(bool value) => AutostartService.SetEnabled(value);

    partial void OnDarkThemeChanged(bool value)
    {
        _settings.DarkTheme = value;
        SettingsStore.Save(_settings);
        ThemeService.Apply(value);
    }
}