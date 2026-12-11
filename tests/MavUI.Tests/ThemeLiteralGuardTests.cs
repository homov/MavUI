using System.Text.RegularExpressions;
using Xunit;

namespace MavUI.Tests;

public class ThemeLiteralGuardTests
{
    // Layout/design attributes that must use theme resources or bindings in control themes.
    // Generated token dictionaries are excluded (they define the tokens).
    private static readonly string[] GuardedAttributes =
    [
        "BorderThickness",
        "Padding",
        "Margin",
        "Spacing",
        "CornerRadius",
        "Width",
        "Height",
        "MinWidth",
        "MinHeight",
        "MaxWidth",
        "MaxHeight",
        "Size",
        "StrokeThickness",
        "FontSize",
        "Opacity",
    ];

    private static readonly Regex LiteralAttributeRegex = BuildRegex();
    private static readonly Regex StaticSizeTokenRegex = new(
        @"StaticResource\s+(Mav\.(?:Size|Space|Spacing|Shape|Thickness|BorderThickness|Radius)\.[A-Za-z0-9_.]+)",
        RegexOptions.Compiled | RegexOptions.CultureInvariant);

    [Fact]
    public void Control_themes_do_not_use_numeric_literals_for_layout_attributes()
    {
        var themesDir = FindThemesDirectory();
        Assert.True(Directory.Exists(themesDir), $"Themes directory not found: {themesDir}");

        var violations = new List<string>();

        foreach (var file in EnumerateThemeFiles(themesDir))
        {
            var lines = File.ReadAllLines(file);
            for (var i = 0; i < lines.Length; i++)
            {
                var line = lines[i];
                foreach (Match match in LiteralAttributeRegex.Matches(line))
                {
                    var attr = match.Groups[1].Value;
                    var value = match.Groups[2].Value;

                    // Allow markup extensions/bindings/resources.
                    if (value.StartsWith('{'))
                        continue;

                    // Allow non-numeric symbolic values such as Auto/NaN.
                    if (!Regex.IsMatch(value, @"\d"))
                        continue;

                    var relative = Path.GetRelativePath(FindRepoRoot(themesDir), file).Replace('\\', '/');
                    violations.Add($"{relative}:{i + 1}: {attr}=\"{value}\"");
                }
            }
        }

        Assert.True(
            violations.Count == 0,
            "Theme layout literals found (use DynamicResource/TemplateBinding tokens instead):"
            + Environment.NewLine
            + string.Join(Environment.NewLine, violations));
    }

    [Fact]
    public void Control_themes_do_not_use_staticresource_for_density_sensitive_tokens()
    {
        var themesDir = FindThemesDirectory();
        Assert.True(Directory.Exists(themesDir), $"Themes directory not found: {themesDir}");

        var violations = new List<string>();

        foreach (var file in EnumerateThemeFiles(themesDir))
        {
            var lines = File.ReadAllLines(file);
            for (var i = 0; i < lines.Length; i++)
            {
                var line = lines[i];
                foreach (Match match in StaticSizeTokenRegex.Matches(line))
                {
                    var key = match.Groups[1].Value;
                    var relative = Path.GetRelativePath(FindRepoRoot(themesDir), file).Replace('\\', '/');
                    violations.Add($"{relative}:{i + 1}: StaticResource {key}");
                }
            }
        }

        Assert.True(
            violations.Count == 0,
            "Density-sensitive tokens must use DynamicResource (StaticResource snapshots and breaks density switching):"
            + Environment.NewLine
            + string.Join(Environment.NewLine, violations));
    }

    private static IEnumerable<string> EnumerateThemeFiles(string themesDir)
    {
        return Directory.EnumerateFiles(themesDir, "*.axaml", SearchOption.AllDirectories)
            .Where(path => !path.Replace('\\', '/').Contains("/Generated/", StringComparison.Ordinal))
            .OrderBy(path => path, StringComparer.Ordinal);
    }

    private static Regex BuildRegex()
    {
        var attrs = string.Join("|", GuardedAttributes.Select(Regex.Escape));
        // Matches Attribute="value" (value captured). We filter bindings/numeric in code for clarity.
        return new Regex(@"\b(" + attrs + @")\s*=\s*""([^""]*)""", RegexOptions.Compiled | RegexOptions.CultureInvariant);
    }

    private static string FindThemesDirectory()
    {
        var repoRoot = FindRepoRootFromBaseDirectory();
        return Path.Combine(repoRoot, "src", "MavUI", "Themes");
    }

    private static string FindRepoRoot(string themesDir)
    {
        // themesDir is <root>/src/MavUI/Themes
        return Path.GetFullPath(Path.Combine(themesDir, "..", "..", ".."));
    }

    private static string FindRepoRootFromBaseDirectory()
    {
        // Walk up from the test base directory to find the source tree.
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        for (var i = 0; i < 10 && dir is not null; i++, dir = dir.Parent)
        {
            var candidate = Path.Combine(dir.FullName, "src", "MavUI", "Themes");
            if (Directory.Exists(candidate) && File.Exists(Path.Combine(dir.FullName, "MavUI.slnx")))
                return dir.FullName;
        }

        // Fallback: try relative to current directory.
        var cwd = new DirectoryInfo(Directory.GetCurrentDirectory());
        for (var i = 0; i < 10 && cwd is not null; i++, cwd = cwd.Parent)
        {
            var candidate = Path.Combine(cwd.FullName, "src", "MavUI", "Themes");
            if (Directory.Exists(candidate) && File.Exists(Path.Combine(cwd.FullName, "MavUI.slnx")))
                return cwd.FullName;
        }

        throw new DirectoryNotFoundException(
            $"Could not locate repository root containing src/MavUI/Themes from '{AppContext.BaseDirectory}'.");
    }
}
