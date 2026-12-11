using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;

namespace MavUI.Controls;

/// <summary>
/// Material Design 3 radio button. Derives from the Avalonia radio button, so grouping,
/// arrow-key navigation and automation keep their normal behaviour.
/// </summary>
public class RadioButton : Avalonia.Controls.RadioButton
{
    /// <summary>Defines the <see cref="Label"/> property.</summary>
    public static readonly StyledProperty<string?> LabelProperty =
        AvaloniaProperty.Register<RadioButton, string?>(nameof(Label));

    /// <summary>Defines the <see cref="SupportingText"/> property.</summary>
    public static readonly StyledProperty<string?> SupportingTextProperty =
        AvaloniaProperty.Register<RadioButton, string?>(nameof(SupportingText));

    static RadioButton()
    {
        SupportingTextProperty.Changed.AddClassHandler<RadioButton>(static (radio, _) => radio.UpdateSupportingText());
    }

    /// <summary>Gets or sets the label next to the radio.</summary>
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

    private TextBlock? _supporting;

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(RadioButton);

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        _supporting = e.NameScope.Find<TextBlock>("PART_Supporting");
        UpdateSupportingText();
    }

    private void UpdateSupportingText()
    {
        if (_supporting is not null)
            _supporting.IsVisible = !string.IsNullOrEmpty(SupportingText);
    }
}
