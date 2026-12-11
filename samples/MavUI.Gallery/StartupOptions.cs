using System.Globalization;

namespace MavUI.Gallery;

/// <summary>Command line switches understood by the gallery.</summary>
internal sealed class StartupOptions
{
    private const string DefaultScreenshotPath = "artifacts/screenshots/gallery.png";

    internal static StartupOptions Current { get; private set; } = new();

    /// <summary>When set, the gallery renders one frame to this file and exits.</summary>
    internal string? ScreenshotPath { get; private init; }

    /// <summary>Layout profile: <c>desktop</c> or <c>android</c>.</summary>
    internal string Profile { get; private init; } = "desktop";

    /// <summary>Requested theme variant: <c>light</c> or <c>dark</c>.</summary>
    internal string Theme { get; private init; } = "light";

    internal bool IsAndroid => Profile.Equals("android", StringComparison.OrdinalIgnoreCase);

    internal static StartupOptions Parse(string[] args)
    {
        string? screenshot = null;
        var profile = "desktop";
        var theme = "light";

        for (var i = 0; i < args.Length; i++)
        {
            var arg = args[i];

            if (arg is "--screenshot" or "-s")
            {
                screenshot = i + 1 < args.Length && !args[i + 1].StartsWith('-')
                    ? args[++i]
                    : DefaultScreenshotPath;
            }
            else if (arg.StartsWith("--screenshot=", StringComparison.Ordinal))
            {
                screenshot = arg["--screenshot=".Length..];
            }
            else if (arg is "--profile" or "-p" && i + 1 < args.Length)
            {
                profile = args[++i];
            }
            else if (arg.StartsWith("--profile=", StringComparison.Ordinal))
            {
                profile = arg["--profile=".Length..];
            }
            else if (arg is "--theme" or "-t" && i + 1 < args.Length)
            {
                theme = args[++i];
            }
            else if (arg.StartsWith("--theme=", StringComparison.Ordinal))
            {
                theme = arg["--theme=".Length..];
            }
        }

        Current = new StartupOptions
        {
            ScreenshotPath = string.IsNullOrWhiteSpace(screenshot) ? null : screenshot,
            Profile = profile,
            Theme = theme,
        };

        return Current;
    }

    internal bool IsDarkTheme => Theme.Equals("dark", StringComparison.OrdinalIgnoreCase);

    /// <summary>Resolves the screenshot path against the current directory.</summary>
    internal string ResolveScreenshotPath() =>
        Path.GetFullPath(ScreenshotPath ?? DefaultScreenshotPath, Directory.GetCurrentDirectory());

    /// <summary>Returns the size of the simulated device for the current profile.</summary>
    internal (int Width, int Height) GetWindowSize() => IsAndroid ? (412, 915) : (960, 640);

    internal string Describe() =>
        string.Create(CultureInfo.InvariantCulture, $"profile: {Profile}, size: {GetWindowSize()}");
}
