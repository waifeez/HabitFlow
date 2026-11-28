using System.Windows;
using HabitFlow.App.Services;
using HabitFlow.App.ViewModels;
using Microsoft.Win32;

namespace HabitFlow.App;

public partial class MainWindow : Window
{
    private readonly MainViewModel _vm = new();
    private readonly AppSettings _settings = SettingsStore.Load();
    private readonly ReminderService _reminders;
    private readonly bool _startMinimized =
        Environment.GetCommandLineArgs().Contains(AutostartService.MinimizedArg);

    public MainWindow()
    {
        InitializeComponent();
        DataContext = _vm;
        SettingsRoot.DataContext = new SettingsViewModel(_settings);

        ThemeService.Apply(_settings.DarkTheme);

        Tray.Icon = TrayIconFactory.Create();
        _reminders = new ReminderService(_settings, Tray);
        _reminders.Start();

        // запуск вместе с Windows: сразу в трей, без окна
        if (_startMinimized)
        {
            ShowInTaskbar = false;
            WindowState = WindowState.Minimized;
        }

        Loaded += async (_, _) =>
        {
            if (_startMinimized) Hide();
            await _vm.LoadAsync();
        };
    }

    // Сворачивание убирает окно в трей
    protected override void OnStateChanged(EventArgs e)
    {
        base.OnStateChanged(e);
        if (WindowState == WindowState.Minimized)
            Hide();
    }

    protected override void OnClosed(EventArgs e)
    {
        Tray.Dispose();
        base.OnClosed(e);
    }

    private async void ShowFromTray()
    {
        ShowInTaskbar = true;
        Show();
        WindowState = WindowState.Normal;
        Activate();
        await _vm.LoadAsync();
    }

    private void Tray_DoubleClick(object sender, RoutedEventArgs e) => ShowFromTray();

    private void Open_Click(object sender, RoutedEventArgs e) => ShowFromTray();

    private void Exit_Click(object sender, RoutedEventArgs e) => Application.Current.Shutdown();

    private void TestNotification_Click(object sender, RoutedEventArgs e) => _reminders.ShowTest();

    private async void ExportCsv_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new SaveFileDialog
        {
            Title = "Экспорт данных",
            Filter = "Файл CSV (*.csv)|*.csv",
            FileName = $"habitflow_{DateTime.Now:yyyy-MM-dd}.csv"
        };

        if (dialog.ShowDialog() != true) return;

        try
        {
            var count = await ExportService.ExportCsvAsync(dialog.FileName);
            MessageBox.Show($"Экспорт выполнен. Отметок в файле: {count}.", "HabitFlow",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Не удалось сохранить файл:\n{ex.Message}", "HabitFlow",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}