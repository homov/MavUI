using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace MavUI.Controls;

/// <summary>Material Design 3 type scale roles.</summary>
public enum TypeStyle
{
    /// <summary>57/64, the largest display text.</summary>
    DisplayLarge,

    /// <summary>45/52 display text.</summary>
    DisplayMedium,

    /// <summary>36/44 display text.</summary>
    DisplaySmall,

    /// <summary>32/40 large headline.</summary>
    HeadlineLarge,

    /// <summary>28/36 headline.</summary>
    HeadlineMedium,

    /// <summary>24/32 small headline.</summary>
    HeadlineSmall,

    /// <summary>22/28 large title.</summary>
    TitleLarge,

    /// <summary>16/24 title.</summary>
    TitleMedium,

    /// <summary>14/20 small title.</summary>
    TitleSmall,

    /// <summary>16/24 large body text.</summary>
    BodyLarge,

    /// <summary>14/20 body text, the default.</summary>
    BodyMedium,

    /// <summary>12/16 small body text.</summary>
    BodySmall,

    /// <summary>14/20 large label, used by buttons.</summary>
    LabelLarge,

    /// <summary>12/16 label.</summary>
    LabelMedium,

    /// <summary>11/16 small label.</summary>
    LabelSmall,
}

/// <summary>
/// Applies a Material Design type scale role to a text element. Values come from the generated
/// typography tokens, so changing the token file changes every text that opts in.
/// </summary>
/// <example>
/// <code>&lt;TextBlock Text="Title" m:Typography.Style="TitleLarge" /&gt;</code>
/// </example>
public sealed class Typography
{
    /// <summary>Defines the attached <c>Typography.Style</c> property.</summary>
    public static readonly AttachedProperty<TypeStyle> StyleProperty =
        AvaloniaProperty.RegisterAttached<Typography, TextBlock, TypeStyle>("Style");

    private Typography()
    {
    }

    static Typography() => StyleProperty.Changed.AddClassHandler<TextBlock>(static (block, _) => OnStyleChanged(block));

    /// <summary>Gets the type scale role of the text block.</summary>
    public static TypeStyle GetStyle(TextBlock block) => block.GetValue(StyleProperty);

    /// <summary>Sets the type scale role of the text block.</summary>
    public static void SetStyle(TextBlock block, TypeStyle value) => block.SetValue(StyleProperty, value);

    private static void OnStyleChanged(TextBlock block)
    {
        Apply(block);

        // The block may be styled before it is attached, when resources are not reachable yet.
        block.AttachedToVisualTree -= OnAttached;
        block.AttachedToVisualTree += OnAttached;
    }

    private static void OnAttached(object? sender, VisualTreeAttachmentEventArgs e)
    {
        if (sender is TextBlock block)
            Apply(block);
    }

    private static void Apply(TextBlock block)
    {
        if (!block.IsSet(StyleProperty))
            return;

        var style = GetStyle(block);
        var key = "Mav.Type." + style;

        if (!block.TryFindResource(key + ".FontSize", out var fontSize) || fontSize is not double size)
            return;

        block.FontSize = size;

        if (block.TryFindResource(key + ".LineHeight", out var lineHeight) && lineHeight is double height)
            block.LineHeight = height;

        block.FontWeight = style.ToString().StartsWith("Label", StringComparison.Ordinal)
            ? FontWeight.Medium
            : FontWeight.Normal;

        block.AttachedToVisualTree -= OnAttached;
    }
}
