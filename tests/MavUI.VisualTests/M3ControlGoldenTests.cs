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

public class M3ControlGoldenTests
{
    [AvaloniaFact]
    public void M3_controls_render_matches_light_baseline() =>
        Verify("m3-controls-light", new PixelSize(820, 760), ThemeVariant.Light);

    [AvaloniaFact]
    public void M3_controls_render_matches_dark_baseline() =>
        Verify("m3-controls-dark", new PixelSize(820, 760), ThemeVariant.Dark);

    [AvaloniaFact]
    public void M3_controls_render_matches_android_baseline() =>
        Verify("m3-controls-android", new PixelSize(412, 915), ThemeVariant.Light);

    [AvaloniaFact]
    public void M3_controls_render_matches_compact_light_baseline() =>
        Verify("m3-controls-compact-light", new PixelSize(820, 760), ThemeVariant.Light, density: Density.Compact);

    [AvaloniaFact]
    public void M3_controls_render_matches_rtl_light_baseline() =>
        Verify("m3-controls-rtl-light", new PixelSize(820, 760), ThemeVariant.Light, flowDirection: FlowDirection.RightToLeft);

    [AvaloniaFact]
    public void M3_controls_render_matches_2x_light_baseline() =>
        Verify("m3-controls-2x-light", new PixelSize(820, 760), ThemeVariant.Light, renderScaling: 2.0);

    private static void Verify(
        string name,
        PixelSize size,
        ThemeVariant variant,
        Density density = Density.Standard,
        FlowDirection flowDirection = FlowDirection.LeftToRight,
        double renderScaling = 1.0)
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
            Content = M3ControlFixture.Build(),
        };

        // Headless window exposes RenderScaling; set it when supported.
        if (renderScaling != 1.0)
            window.RenderScaling = renderScaling;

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
