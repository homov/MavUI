using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Themes.Fluent;
using Avalonia.Threading;
using MavUI.Theming;
using Xunit;
using Button = MavUI.Controls.Button;
using ButtonVariant = MavUI.Controls.ButtonVariant;

[assembly: AvaloniaTestApplication(typeof(MavUI.Tests.TestAppBuilder))]
[assembly: AvaloniaTestIsolation(AvaloniaTestIsolationLevel.PerAssembly)]

namespace MavUI.Tests;

public static class TestAppBuilder
{
    public static AppBuilder BuildAvaloniaApp() =>
        AppBuilder.Configure<TestApp>().UseHeadless(new AvaloniaHeadlessPlatformOptions());
}

public sealed class TestApp : Application
{
    public override void Initialize()
    {
        Styles.Add(new FluentTheme());
        Styles.Add(new MavTheme());
    }
}

public class ButtonTests
{
    [AvaloniaFact]
    public void Default_variant_is_filled()
    {
        var button = new Button();
        Assert.Equal(ButtonVariant.Filled, button.Variant);
    }

    [AvaloniaFact]
    public void Height_follows_density_profile()
    {
        var theme = Application.Current!.Styles.OfType<MavTheme>().Single();
        var window = new Window { Width = 400, Height = 300 };
        var button = new Button { Content = "label" };
        window.Content = button;
        window.Show();

        try
        {
            theme.Density = Density.Compact;
            Layout();
            Assert.Equal(28, button.Bounds.Height, 1);

            theme.Density = Density.Standard;
            Layout();
            Assert.Equal(40, button.Bounds.Height, 1);

            theme.Density = Density.Comfortable;
            Layout();
            Assert.Equal(48, button.Bounds.Height, 1);
        }
        finally
        {
            theme.Density = Density.Standard;
            window.Close();
        }
    }

    private static void Layout()
    {
        Dispatcher.UIThread.RunJobs();
    }
}
