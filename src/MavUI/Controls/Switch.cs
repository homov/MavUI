using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;

namespace MavUI.Controls;

/// <summary>
/// Material Design 3 switch. Derives from <see cref="ToggleButton"/>: click, Space and automation
/// toggle <see cref="ToggleButton.IsChecked"/>; the template only draws the track and the thumb.
/// </summary>
public class Switch : ToggleButton
{
    /// <summary>Defines the <see cref="Label"/> property.</summary>
    public static readonly StyledProperty<string?> LabelProperty =
        AvaloniaProperty.Register<Switch, string?>(nameof(Label));

    /// <summary>Defines the <see cref="SupportingText"/> property.</summary>
    public static readonly StyledProperty<string?> SupportingTextProperty =
        AvaloniaProperty.Register<Switch, string?>(nameof(SupportingText));

    /// <summary>Defines the <see cref="Icon"/> property.</summary>
    public static readonly StyledProperty<string?> IconProperty =
        AvaloniaProperty.Register<Switch, string?>(nameof(Icon));

    static Switch()
    {
        IconProperty.Changed.AddClassHandler<Switch>(static (toggle, _) => toggle.UpdateIcon());
        SupportingTextProperty.Changed.AddClassHandler<Switch>(static (toggle, _) => toggle.UpdateSupportingText());
        IsCheckedProperty.Changed.AddClassHandler<Switch>(static (toggle, _) => toggle.UpdateIcon());
    }

    /// <summary>Gets or sets the label next to the track.</summary>
    public string? Label
    {
        get => GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }

    /// <summary>Gets or sets the helper text below the label.</summary>
    public string? SupportingText
    {
        get => GetValue(SupportingTextProperty);
        set => SetValue(SupportingTextProperty, value);
    }

    /// <summary>Gets or sets the glyph drawn inside the thumb when checked.</summary>
    public string? Icon
    {
        get => GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    private Icon? _icon;
    private TextBlock? _supporting;

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(Switch);

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        _icon = e.NameScope.Find<Icon>("PART_Icon");
        _supporting = e.NameScope.Find<TextBlock>("PART_Supporting");
        UpdateIcon();
        UpdateSupportingText();
    }

    private void UpdateIcon()
    {
        if (_icon is not null)
            _icon.IsVisible = IsChecked == true && !string.IsNullOrEmpty(Icon);
    }

    private void UpdateSupportingText()
    {
        if (_supporting is not null)
            _supporting.IsVisible = !string.IsNullOrEmpty(SupportingText);
    }
}
