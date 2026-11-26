using System.Windows;
using HabitFlow.App.Services;
using HabitFlow.App.ViewModels;

namespace HabitFlow.App;

public partial class MainWindow : Window
{
    private readonly MainViewModel _vm = new();
    private readonly AppSettings _settings = SettingsStore.Load();
    private readonly ReminderService _reminders;

    public MainWindow()
    {
        InitializeComponent();
        DataContext = _vm;
        SettingsRoot.DataContext = new SettingsViewModel(_settings);

        Tray.Icon = TrayIconFactory.Create();
        _reminders = new ReminderService(_settings, Tray);
        _reminders.Start();

        Loaded += async (_, _) => await _vm.LoadAsync();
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
        Show();
        WindowState = WindowState.Normal;
        Activate();
        await _vm.LoadAsync();
    }

    private void Tray_DoubleClick(object sender, RoutedEventArgs e) => ShowFromTray();

    private void Open_Click(object sender, RoutedEventArgs e) => ShowFromTray();

    private void Exit_Click(object sender, RoutedEventArgs e) => Application.Current.Shutdown();

    private void TestNotification_Click(object sender, RoutedEventArgs e) => _reminders.ShowTest();
}