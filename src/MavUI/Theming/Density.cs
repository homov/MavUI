namespace MavUI.Theming;

/// <summary>Visual density profile: controls spacing and heights, never typography.</summary>
public enum Density
{
    /// <summary>Desktop profile with tight spacing.</summary>
    Compact,

    /// <summary>Material Design 3 specification values.</summary>
    Standard,

    /// <summary>Accessibility and kiosk profile with larger targets.</summary>
    Comfortable,
}
