using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;

namespace MavUI.Controls;

/// <summary>
/// Material Design 3 checkbox. Derives from <see cref="ToggleButton"/>, so checked/indeterminate
/// state, commands, keyboard activation and automation come from the base class.
/// </summary>
[PseudoClasses(":error")]
public class Checkbox : ToggleButton
{
    /// <summary>Defines the <see cref="Label"/> property.</summary>
    public static readonly StyledProperty<string?> LabelProperty =
        AvaloniaProperty.Register<Checkbox, string?>(nameof(Label));

    /// <summary>Defines the <see cref="SupportingText"/> property.</summary>
    public static readonly StyledProperty<string?> SupportingTextProperty =
        AvaloniaProperty.Register<Checkbox, string?>(nameof(SupportingText));

    /// <summary>Defines the <see cref="ErrorText"/> property.</summary>
    public static readonly StyledProperty<string?> ErrorTextProperty =
        AvaloniaProperty.Register<Checkbox, string?>(nameof(ErrorText));

    /// <summary>Defines the <see cref="IsError"/> property.</summary>
    public static readonly StyledProperty<bool> IsErrorProperty =
        AvaloniaProperty.Register<Checkbox, bool>(nameof(IsError));

    static Checkbox()
    {
        IsErrorProperty.Changed.AddClassHandler<Checkbox>(static (box, _) => box.UpdateErrorState());
        ErrorTextProperty.Changed.AddClassHandler<Checkbox>(static (box, _) => box.UpdateErrorState());
        SupportingTextProperty.Changed.AddClassHandler<Checkbox>(static (box, _) => box.UpdateSupportingText());
    }

    /// <summary>Gets or sets the label next to the box.</summary>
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

    /// <summary>Gets or sets the error text shown below the label.</summary>
    public string? ErrorText
    {
        get => GetValue(ErrorTextProperty);
        set => SetValue(ErrorTextProperty, value);
    }

    /// <summary>Gets or sets whether the checkbox is in the error state.</summary>
    public bool IsError
    {
        get => GetValue(IsErrorProperty);
        set => SetValue(IsErrorProperty, value);
    }

    private TextBlock? _error;
    private TextBlock? _supporting;

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(Checkbox);

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        _error = e.NameScope.Find<TextBlock>("PART_Error");
        _supporting = e.NameScope.Find<TextBlock>("PART_Supporting");
        UpdateErrorState();
        UpdateSupportingText();
    }

    private void UpdateErrorState()
    {
        PseudoClasses.Set(":error", IsError);

        if (_error is not null)
            _error.IsVisible = IsError && !string.IsNullOrEmpty(ErrorText);
    }

    private void UpdateSupportingText()
    {
        if (_supporting is not null)
            _supporting.IsVisible = !string.IsNullOrEmpty(SupportingText);
    }
}
