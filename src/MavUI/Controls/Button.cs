using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;

namespace MavUI.Controls;

/// <summary>
/// Material Design 3 button. Derives from the Avalonia button, so <c>Command</c>,
/// <c>Click</c>, access keys and automation come for free.
/// </summary>
[PseudoClasses(":filled", ":tonal", ":outlined", ":text", ":elevated")]
public class Button : Avalonia.Controls.Button
{
    /// <summary>Defines the <see cref="Variant"/> property.</summary>
    public static readonly StyledProperty<ButtonVariant> VariantProperty =
        AvaloniaProperty.Register<Button, ButtonVariant>(nameof(Variant));

    /// <summary>Defines the <see cref="LeadingIcon"/> property.</summary>
    public static readonly StyledProperty<string?> LeadingIconProperty =
        AvaloniaProperty.Register<Button, string?>(nameof(LeadingIcon));

    /// <summary>Defines the <see cref="TrailingIcon"/> property.</summary>
    public static readonly StyledProperty<string?> TrailingIconProperty =
        AvaloniaProperty.Register<Button, string?>(nameof(TrailingIcon));

    /// <summary>Defines the <see cref="ContentPadding"/> property.</summary>
    public static readonly StyledProperty<Thickness> ContentPaddingProperty =
        AvaloniaProperty.Register<Button, Thickness>(nameof(ContentPadding), new Thickness(24, 0));

    private Icon? _leadingIcon;
    private Icon? _trailingIcon;

    static Button()
    {
        VariantProperty.Changed.AddClassHandler<Button>(static (button, _) => button.UpdateVariantPseudoClasses());
        LeadingIconProperty.Changed.AddClassHandler<Button>(static (button, _) => button.UpdateIcons());
        TrailingIconProperty.Changed.AddClassHandler<Button>(static (button, _) => button.UpdateIcons());
    }

    /// <summary>Gets or sets the visual variant of the button.</summary>
    public ButtonVariant Variant
    {
        get => GetValue(VariantProperty);
        set => SetValue(VariantProperty, value);
    }

    /// <summary>Gets or sets the glyph shown before the content, usually an <see cref="Icons"/> member.</summary>
    public string? LeadingIcon
    {
        get => GetValue(LeadingIconProperty);
        set => SetValue(LeadingIconProperty, value);
    }

    /// <summary>Gets or sets the glyph shown after the content, usually an <see cref="Icons"/> member.</summary>
    public string? TrailingIcon
    {
        get => GetValue(TrailingIconProperty);
        set => SetValue(TrailingIconProperty, value);
    }

    /// <summary>Gets or sets the padding between the container and the icon/content row.</summary>
    public Thickness ContentPadding
    {
        get => GetValue(ContentPaddingProperty);
        set => SetValue(ContentPaddingProperty, value);
    }

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(Button);

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);

        _leadingIcon = e.NameScope.Find<Icon>("PART_LeadingIcon");
        _trailingIcon = e.NameScope.Find<Icon>("PART_TrailingIcon");

        UpdateVariantPseudoClasses();
        UpdateIcons();
    }

    private void UpdateIcons()
    {
        if (_leadingIcon is not null)
            _leadingIcon.IsVisible = !string.IsNullOrEmpty(LeadingIcon);

        if (_trailingIcon is not null)
            _trailingIcon.IsVisible = !string.IsNullOrEmpty(TrailingIcon);
    }

    private void UpdateVariantPseudoClasses()
    {
        var variant = Variant;
        PseudoClasses.Set(":filled", variant == ButtonVariant.Filled);
        PseudoClasses.Set(":tonal", variant == ButtonVariant.Tonal);
        PseudoClasses.Set(":outlined", variant == ButtonVariant.Outlined);
        PseudoClasses.Set(":text", variant == ButtonVariant.Text);
        PseudoClasses.Set(":elevated", variant == ButtonVariant.Elevated);
    }
}
