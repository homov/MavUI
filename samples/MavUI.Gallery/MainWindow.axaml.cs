using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.Styling;
using MavUI.Theming;

namespace MavUI.Gallery;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        AvaloniaXamlLoader.Load(this);
        UpdateStatus();
    }

    private void OnToggleTheme(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var app = Application.Current!;
        app.RequestedThemeVariant = app.ActualThemeVariant == ThemeVariant.Dark
            ? ThemeVariant.Light
            : ThemeVariant.Dark;
        UpdateStatus();
    }

    private void OnToggleDensity(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        App.Theme.Density = App.Theme.Density switch
        {
            Density.Compact => Density.Standard,
            Density.Standard => Density.Comfortable,
            _ => Density.Compact,
        };
        UpdateStatus();
    }

    private void UpdateStatus()
    {
        var app = Application.Current!;
        if (this.FindControl<TextBlock>("Status") is { } status)
            status.Text = $"density: {App.Theme.Density}, variant: {app.ActualThemeVariant}";
    }
}
