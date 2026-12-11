using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Threading;
using MavUI.Theming;
using Xunit;

namespace MavUI.VisualTests;

public class FormControlGoldenTests
{
    [AvaloniaFact]
    public void Form_controls_render_matches_light_baseline() =>
        Verify("form-controls-light", new PixelSize(800, 760), ThemeVariant.Light);

    [AvaloniaFact]
    public void Form_controls_render_matches_dark_baseline() =>
        Verify("form-controls-dark", new PixelSize(800, 760), ThemeVariant.Dark);

    [AvaloniaFact]
    public void Form_controls_render_matches_android_baseline() =>
        Verify("form-controls-android", new PixelSize(412, 915), ThemeVariant.Light);

    [AvaloniaFact]
    public void Form_controls_render_matches_compact_light_baseline() =>
        Verify("form-controls-compact-light", new PixelSize(800, 760), ThemeVariant.Light, density: Density.Compact);

    [AvaloniaFact]
    public void Form_controls_render_matches_rtl_light_baseline() =>
        Verify("form-controls-rtl-light", new PixelSize(800, 760), ThemeVariant.Light, flowDirection: FlowDirection.RightToLeft);

    private static void Verify(
        string name,
        PixelSize size,
        ThemeVariant variant,
        Density density = Density.Standard,
        FlowDirection flowDirection = FlowDirection.LeftToRight)
    {
        var application = Application.Current!;
        application.RequestedThemeVariant = variant;

        var theme = application.Styles.OfType<MavTheme>().Single();
        theme.Density = density;

        var window = new Window
        {
            Width = size.Width,
            Height = size.Height,
            FlowDirection = flowDirection,
            Content = FormControlFixture.Build(),
        };

        window.Show();

        try
        {
            Dispatcher.UIThread.RunJobs();
            Dispatcher.UIThread.RunJobs();

            var frame = window.CaptureRenderedFrame();
            Assert.NotNull(frame);

            ImageAssert.MatchesBaseline(name, frame!);
        }
        finally
        {
            window.Close();
            application.RequestedThemeVariant = ThemeVariant.Light;
            theme.Density = Density.Standard;
        }
    }
}
