using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.Styling;

namespace MavUI.Theming;

/// <summary>
/// The MavUI theme: Material Design 3 tokens, density profiles and control themes.
/// Add it once to <see cref="Application.Styles"/> after the base theme.
/// </summary>
/// <example>
/// <code>
/// Application.Current!.Styles.Add(new MavTheme { Density = Density.Compact });
/// </code>
/// </example>
public sealed partial class MavTheme : Styles
{
    private Density _density = Density.Standard;

    /// <summary>Creates the theme with the standard density profile.</summary>
    public MavTheme()
    {
        AvaloniaXamlLoader.Load(this);
        ApplyShapes();
        ApplyDensity(_density);
    }

    /// <summary>
    /// Gets or sets the visual density profile. Changing it updates every size token in place,
    /// so live controls re-measure without a restart.
    /// </summary>
    public Density Density
    {
        get => _density;
        set
        {
            if (_density == value)
                return;

            _density = value;
            ApplyDensity(value);
        }
    }

    private void ApplyShapes()
    {
        foreach (var (key, value) in TokenResources.Shapes)
            Resources[key] = value;
    }

    private void ApplyDensity(Density density)
    {
        var profile = density switch
        {
            Density.Compact => TokenResources.Compact,
            Density.Comfortable => TokenResources.Comfortable,
            _ => TokenResources.Standard,
        };

        foreach (var (key, value) in profile)
            Resources[key] = value;
    }
}
