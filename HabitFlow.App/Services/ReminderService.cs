using System.Windows.Threading;
using Hardcodet.Wpf.TaskbarNotification;
using HabitFlow.Core.Models;
using HabitFlow.Data;

namespace HabitFlow.App.Services;

public class ReminderService
{
    private readonly DispatcherTimer _timer = new() { Interval = TimeSpan.FromSeconds(30) };
    private readonly AppSettings _settings;
    private readonly TaskbarIcon _tray;
    private readonly HabitRepository _repo = new();

    // за какой день и на какое время напоминание уже обработано
    private (DateOnly Day, TimeOnly Due)? _lastKey;

    public ReminderService(AppSettings settings, TaskbarIcon tray)
    {
        _settings = settings;
        _tray = tray;
        _timer.Tick += async (_, _) => await CheckAsync();
    }

    public void Start() => _timer.Start();

    public void ShowTest() =>
        _tray.ShowBalloonTip("HabitFlow", "Так будут выглядеть напоминания", BalloonIcon.Info);

    private async Task CheckAsync()
    {
        if (!_settings.ReminderEnabled) return;

        var now = DateTime.Now;
        var today = DateOnly.FromDateTime(now);
        var due = new TimeOnly(_settings.ReminderHour, _settings.ReminderMinute);

        if (TimeOnly.FromDateTime(now) < due) return;
        if (_lastKey == (today, due)) return;

        _lastKey = (today, due);

        var habits = await _repo.GetAllAsync();
        var pending = habits
            .Where(h => WeekDays.IsScheduled(h.Days, today) && h.Logs.All(l => l.Date != today))
            .ToList();

        if (pending.Count == 0) return;

        var names = string.Join(", ", pending.Take(3).Select(h => $"{h.Emoji} {h.Name}"));
        if (pending.Count > 3) names += $" и ещё {pending.Count - 3}";

        _tray.ShowBalloonTip("Не забудьте отметить привычки", names, BalloonIcon.Info);
    }
}