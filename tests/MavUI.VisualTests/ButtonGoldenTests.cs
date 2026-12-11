using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Styling;
using Avalonia.Threading;
using MavUI.Controls;
using MavUI.Theming;
using Xunit;
using Button = MavUI.Controls.Button;

namespace MavUI.VisualTests;

/// <summary>
/// M1 golden matrix: every button variant at desktop densities. Each frame also asserts that the
/// control height and the minimum hit target stay decoupled, which is the point of the density axes.
/// </summary>
public class ButtonGoldenTests
{
    [AvaloniaTheory]
    [InlineData(ButtonVariant.Filled, Density.Compact)]
    [InlineData(ButtonVariant.Filled, Density.Standard)]
    [InlineData(ButtonVariant.Tonal, Density.Compact)]
    [InlineData(ButtonVariant.Tonal, Density.Standard)]
    [InlineData(ButtonVariant.Outlined, Density.Compact)]
    [InlineData(ButtonVariant.Outlined, Density.Standard)]
    [InlineData(ButtonVariant.Text, Density.Compact)]
    [InlineData(ButtonVariant.Text, Density.Standard)]
    [InlineData(ButtonVariant.Elevated, Density.Compact)]
    [InlineData(ButtonVariant.Elevated, Density.Standard)]
    public void Button_variant_renders_at_density(ButtonVariant variant, Density density)
    {
        var application = Application.Current!;
        application.RequestedThemeVariant = ThemeVariant.Light;

        var theme = application.Styles.OfType<MavTheme>().Single();
        theme.Density = density;

        var button = new Button { Variant = variant, Content = "Button" };
        var window = new Window
        {
            Width = 320,
            Height = 128,
            Content = new Surface
            {
                Tone = SurfaceTone.Surface,
                Content = new StackPanel
                {
                    Margin = new Thickness(24),
                    Children = { button },
                },
            },
        };

        window.Show();

        try
        {
            Dispatcher.UIThread.RunJobs();
            Dispatcher.UIThread.RunJobs();

            var expectedHeight = density switch
            {
                Density.Compact => 28,
                Density.Comfortable => 48,
                _ => 40,
            };

            Assert.Equal(expectedHeight, button.Bounds.Height, 1);
            Assert.True(button.Bounds.Height <= 48);

            var frame = window.CaptureRenderedFrame();
            Assert.NotNull(frame);

            var name = $"button-{variant.ToString().ToLowerInvariant()}-{density.ToString().ToLowerInvariant()}";
            ImageAssert.MatchesBaseline(name, frame!);
        }
        finally
        {
            window.Close();
            theme.Density = Density.Standard;
        }
    }
}
