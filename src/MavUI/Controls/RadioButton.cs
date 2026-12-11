using Avalonia;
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

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(RadioButton);
}
