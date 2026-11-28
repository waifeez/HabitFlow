using MaterialDesignThemes.Wpf;

namespace HabitFlow.App.Services;

public static class ThemeService
{
    public static void Apply(bool dark)
    {
        var helper = new PaletteHelper();
        var theme = helper.GetTheme();
        theme.SetBaseTheme(dark ? Theme.Dark : Theme.Light);
        helper.SetTheme(theme);
    }
}