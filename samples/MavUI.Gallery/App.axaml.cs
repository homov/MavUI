using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Avalonia.Media.Imaging;
using Avalonia.Styling;
using Avalonia.Threading;
using MavUI.Theming;

namespace MavUI.Gallery;

public partial class App : Application
{
    public static MavTheme Theme { get; private set; } = null!;

    public override void Initialize() => AvaloniaXamlLoader.Load(this);

    public override void OnFrameworkInitializationCompleted()
    {
        RequestedThemeVariant = StartupOptions.Current.IsDarkTheme ? ThemeVariant.Dark : ThemeVariant.Light;

        Theme = new MavTheme();

        if (StartupOptions.Current.IsAndroid)
            Theme.Density = Density.Standard;

        Styles.Add(Theme);

        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var (width, height) = StartupOptions.Current.GetWindowSize();
            var window = new MainWindow
            {
                Width = width,
                Height = height,
                CanResize = StartupOptions.Current.ScreenshotPath is null,
            };
            desktop.MainWindow = window;

            if (StartupOptions.Current.ScreenshotPath is not null)
                window.Opened += (_, _) => Capture(window, desktop);
        }

        base.OnFrameworkInitializationCompleted();
    }

    private static void Capture(MainWindow window, IClassicDesktopStyleApplicationLifetime desktop)
    {
        // One layout pass so that density tokens and templates are settled before the frame.
        Dispatcher.UIThread.Post(
            () =>
            {
                var path = StartupOptions.Current.ResolveScreenshotPath();
                Directory.CreateDirectory(Path.GetDirectoryName(path)!);

                var size = new PixelSize(
                    Math.Max(1, (int)Math.Round(window.Bounds.Width)),
                    Math.Max(1, (int)Math.Round(window.Bounds.Height)));

                using var bitmap = new RenderTargetBitmap(size, new Vector(96, 96));
                bitmap.Render(window);
                bitmap.Save(path, PngBitmapEncoderOptions.Default);

                Console.WriteLine($"screenshot: {path}");
                Console.WriteLine(StartupOptions.Current.Describe());

                desktop.Shutdown();
            },
            DispatcherPriority.Background);
    }
}
