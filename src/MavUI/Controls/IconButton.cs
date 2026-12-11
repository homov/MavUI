using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Input;

namespace MavUI.Controls;

/// <summary>Material Design 3 icon button variants.</summary>
public enum IconButtonVariant
{
    /// <summary>Icon only, no container.</summary>
    Standard,

    /// <summary>Filled with the primary color.</summary>
    Filled,

    /// <summary>Filled with the secondary container color.</summary>
    Tonal,

    /// <summary>Outlined container.</summary>
    Outlined,
}

/// <summary>
/// Material Design 3 icon button. Derives from the Avalonia button, so <c>Command</c>,
/// <c>Click</c> and automation are inherited.
/// </summary>
[PseudoClasses(":standard", ":filled", ":tonal", ":outlined", ":toggle", ":checked")]
public class IconButton : Avalonia.Controls.Button
{
    /// <summary>Defines the <see cref="Variant"/> property.</summary>
    public static readonly StyledProperty<IconButtonVariant> VariantProperty =
        AvaloniaProperty.Register<IconButton, IconButtonVariant>(nameof(Variant));

    /// <summary>Defines the <see cref="Icon"/> property.</summary>
    public static readonly StyledProperty<string?> IconProperty =
        AvaloniaProperty.Register<IconButton, string?>(nameof(Icon));

    /// <summary>Defines the <see cref="IsToggle"/> property.</summary>
    public static readonly StyledProperty<bool> IsToggleProperty =
        AvaloniaProperty.Register<IconButton, bool>(nameof(IsToggle));

    /// <summary>Defines the <see cref="IsChecked"/> property.</summary>
    public static readonly StyledProperty<bool> IsCheckedProperty =
        AvaloniaProperty.Register<IconButton, bool>(nameof(IsChecked));

    /// <summary>Defines the <see cref="Tooltip"/> property.</summary>
    public static readonly StyledProperty<object?> TooltipProperty =
        AvaloniaProperty.Register<IconButton, object?>(nameof(Tooltip));

    static IconButton()
    {
        VariantProperty.Changed.AddClassHandler<IconButton>(static (button, _) => button.UpdatePseudoClasses());
        IsToggleProperty.Changed.AddClassHandler<IconButton>(static (button, _) => button.UpdatePseudoClasses());
        IsCheckedProperty.Changed.AddClassHandler<IconButton>(static (button, _) => button.UpdatePseudoClasses());
        TooltipProperty.Changed.AddClassHandler<IconButton>(static (button, _) => button.UpdateTooltip());
    }

    /// <summary>Gets or sets the visual variant.</summary>
    public IconButtonVariant Variant
    {
        get => GetValue(VariantProperty);
        set => SetValue(VariantProperty, value);
    }

    /// <summary>Gets or sets the glyph shown in the button.</summary>
    public string? Icon
    {
        get => GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    /// <summary>Gets or sets whether the button toggles <see cref="IsChecked"/> instead of clicking.</summary>
    public bool IsToggle
    {
        get => GetValue(IsToggleProperty);
        set => SetValue(IsToggleProperty, value);
    }

    /// <summary>Gets or sets the selected state of a toggle button.</summary>
    public bool IsChecked
    {
        get => GetValue(IsCheckedProperty);
        set => SetValue(IsCheckedProperty, value);
    }

    /// <summary>
    /// Gets or sets the tooltip shown on hover and long press. Assigning it is equivalent to
    /// <c>ToolTip.SetTip</c>, which is what accessibility guidelines ask for icon-only controls.
    /// </summary>
    public object? Tooltip
    {
        get => GetValue(TooltipProperty);
        set => SetValue(TooltipProperty, value);
    }

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(IconButton);

    /// <inheritdoc />
    protected override void OnClick()
    {
        if (IsToggle)
        {
            IsChecked = !IsChecked;
            return;
        }

        base.OnClick();
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        UpdatePseudoClasses();
    }

    private void UpdatePseudoClasses()
    {
        var variant = Variant;
        PseudoClasses.Set(":standard", variant == IconButtonVariant.Standard);
        PseudoClasses.Set(":filled", variant == IconButtonVariant.Filled);
        PseudoClasses.Set(":tonal", variant == IconButtonVariant.Tonal);
        PseudoClasses.Set(":outlined", variant == IconButtonVariant.Outlined);
        PseudoClasses.Set(":toggle", IsToggle);
        PseudoClasses.Set(":checked", IsToggle && IsChecked);
    }

    private void UpdateTooltip() => ToolTip.SetTip(this, Tooltip);
}
