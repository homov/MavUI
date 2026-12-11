using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Styling;
using Avalonia.Threading;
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

    private static void Verify(string name, PixelSize size, ThemeVariant variant)
    {
        var application = Application.Current!;
        application.RequestedThemeVariant = variant;

        var window = new Window
        {
            Width = size.Width,
            Height = size.Height,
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
        }
    }
}
