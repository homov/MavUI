using Avalonia.Markup.Xaml;

namespace MavUI.Controls;

/// <summary>Convenience conversions between <see cref="Icons"/> and the glyph string used by <see cref="Icon"/>.</summary>
public static class IconsExtensions
{
    /// <summary>Returns the glyph string for the icon.</summary>
    /// <param name="icon">The icon to render.</param>
    public static string ToGlyph(this Icons icon) => char.ConvertFromUtf32((int)icon);
}

/// <summary>
/// Markup extension that turns an <see cref="Icons"/> value into a glyph string.
/// </summary>
/// <example>
/// <code>&lt;m:Icon Glyph="{m:IconGlyph Add}" /&gt;</code>
/// </example>
public sealed class IconGlyphExtension : MarkupExtension
{
    /// <summary>Creates an empty extension.</summary>
    public IconGlyphExtension()
    {
    }

    /// <summary>Creates an extension for the given icon.</summary>
    /// <param name="icon">The icon to render.</param>
    public IconGlyphExtension(Icons icon) => Icon = icon;

    /// <summary>Gets or sets the icon to render.</summary>
    public Icons Icon { get; set; }

    /// <inheritdoc />
    public override object ProvideValue(IServiceProvider serviceProvider) => Icon.ToGlyph();
}
