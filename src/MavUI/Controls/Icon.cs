using Avalonia;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;

namespace MavUI.Controls;

/// <summary>
/// Material Symbols glyph. Sized square, coloured by <see cref="TemplatedControl.Foreground"/>.
/// </summary>
[PseudoClasses(":filled")]
public class Icon : TemplatedControl
{
    /// <summary>Defines the <see cref="Glyph"/> property.</summary>
    public static readonly StyledProperty<string?> GlyphProperty =
        AvaloniaProperty.Register<Icon, string?>(nameof(Glyph));

    /// <summary>Defines the <see cref="Size"/> property.</summary>
    public static readonly StyledProperty<double> SizeProperty =
        AvaloniaProperty.Register<Icon, double>(nameof(Size), defaultValue: 24d);

    /// <summary>Defines the <see cref="IsFilled"/> property.</summary>
    public static readonly StyledProperty<bool> IsFilledProperty =
        AvaloniaProperty.Register<Icon, bool>(nameof(IsFilled));

    static Icon()
    {
        IsFilledProperty.Changed.AddClassHandler<Icon>(static (icon, _) => icon.UpdatePseudoClasses());
        SizeProperty.Changed.AddClassHandler<Icon>(static (icon, _) => icon.InvalidateMeasure());
    }

    /// <summary>Gets or sets the glyph character, usually produced by <see cref="Icons"/> or <see cref="IconGlyphExtension"/>.</summary>
    public string? Glyph
    {
        get => GetValue(GlyphProperty);
        set => SetValue(GlyphProperty, value);
    }

    /// <summary>Gets or sets the square size in logical pixels. Also the font size of the glyph.</summary>
    public double Size
    {
        get => GetValue(SizeProperty);
        set => SetValue(SizeProperty, value);
    }

    /// <summary>Gets or sets whether the filled style of the icon set is used.</summary>
    public bool IsFilled
    {
        get => GetValue(IsFilledProperty);
        set => SetValue(IsFilledProperty, value);
    }

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(Icon);

    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer() => new IconAutomationPeer(this);

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        UpdatePseudoClasses();
    }

    private void UpdatePseudoClasses() => PseudoClasses.Set(":filled", IsFilled);
}
