using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Automation.Peers;
using Avalonia.Controls.Primitives;

namespace MavUI.Controls;

/// <summary>Material Design 3 chip variants.</summary>
public enum ChipVariant
{
    /// <summary>Action chip that helps the user complete a task.</summary>
    Assist,

    /// <summary>Selectable chip used to filter content.</summary>
    Filter,

    /// <summary>Chip that represents user input such as a tag or contact.</summary>
    Input,

    /// <summary>Chip that offers a suggested action or value.</summary>
    Suggestion,
}

/// <summary>
/// Material Design 3 chip. Assist and suggestion chips act as actions; filter and input chips can
/// also toggle <see cref="IsSelected"/> when clicked.
/// </summary>
[PseudoClasses(":assist", ":filter", ":input", ":suggestion", ":elevated", ":selected")]
public class Chip : Avalonia.Controls.Button
{
    /// <summary>Defines the <see cref="Variant"/> property.</summary>
    public static readonly StyledProperty<ChipVariant> VariantProperty =
        AvaloniaProperty.Register<Chip, ChipVariant>(nameof(Variant));

    /// <summary>Defines the <see cref="Label"/> property.</summary>
    public static readonly StyledProperty<string?> LabelProperty =
        AvaloniaProperty.Register<Chip, string?>(nameof(Label));

    /// <summary>Defines the <see cref="LeadingIcon"/> property.</summary>
    public static readonly StyledProperty<string?> LeadingIconProperty =
        AvaloniaProperty.Register<Chip, string?>(nameof(LeadingIcon));

    /// <summary>Defines the <see cref="TrailingIcon"/> property.</summary>
    public static readonly StyledProperty<string?> TrailingIconProperty =
        AvaloniaProperty.Register<Chip, string?>(nameof(TrailingIcon));

    /// <summary>Defines the <see cref="IsSelected"/> property.</summary>
    public static readonly StyledProperty<bool> IsSelectedProperty =
        AvaloniaProperty.Register<Chip, bool>(nameof(IsSelected));

    /// <summary>Defines the <see cref="IsElevated"/> property.</summary>
    public static readonly StyledProperty<bool> IsElevatedProperty =
        AvaloniaProperty.Register<Chip, bool>(nameof(IsElevated));

    private Icon? _leadingIcon;
    private Icon? _trailingIcon;
    private Icon? _selectedIcon;

    static Chip()
    {
        VariantProperty.Changed.AddClassHandler<Chip>(static (chip, _) => chip.UpdatePseudoClasses());
        LeadingIconProperty.Changed.AddClassHandler<Chip>(static (chip, _) => chip.UpdateIcons());
        TrailingIconProperty.Changed.AddClassHandler<Chip>(static (chip, _) => chip.UpdateIcons());
        IsSelectedProperty.Changed.AddClassHandler<Chip>(static (chip, _) => chip.UpdatePseudoClasses());
        IsElevatedProperty.Changed.AddClassHandler<Chip>(static (chip, _) => chip.UpdatePseudoClasses());
    }

    /// <summary>Gets or sets the visual/behavior variant.</summary>
    public ChipVariant Variant
    {
        get => GetValue(VariantProperty);
        set => SetValue(VariantProperty, value);
    }

    /// <summary>Gets or sets the chip label.</summary>
    public string? Label
    {
        get => GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }

    /// <summary>Gets or sets the leading icon glyph.</summary>
    public string? LeadingIcon
    {
        get => GetValue(LeadingIconProperty);
        set => SetValue(LeadingIconProperty, value);
    }

    /// <summary>Gets or sets the trailing icon glyph.</summary>
    public string? TrailingIcon
    {
        get => GetValue(TrailingIconProperty);
        set => SetValue(TrailingIconProperty, value);
    }

    /// <summary>Gets or sets whether the chip is selected.</summary>
    public bool IsSelected
    {
        get => GetValue(IsSelectedProperty);
        set => SetValue(IsSelectedProperty, value);
    }

    /// <summary>Gets or sets whether the chip uses the elevated container.</summary>
    public bool IsElevated
    {
        get => GetValue(IsElevatedProperty);
        set => SetValue(IsElevatedProperty, value);
    }

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(Chip);

    /// <inheritdoc />
    protected override void OnClick()
    {
        if (Variant is ChipVariant.Filter or ChipVariant.Input)
            SetCurrentValue(IsSelectedProperty, !IsSelected);

        base.OnClick();
    }

    /// <summary>Invokes the chip from automation.</summary>
    internal void PerformClick()
    {
        if (IsEffectivelyEnabled)
            OnClick();
    }

    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer() => new ChipAutomationPeer(this);

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);

        _leadingIcon = e.NameScope.Find<Icon>("PART_LeadingIcon");
        _trailingIcon = e.NameScope.Find<Icon>("PART_TrailingIcon");
        _selectedIcon = e.NameScope.Find<Icon>("PART_SelectedIcon");

        UpdatePseudoClasses();
        UpdateIcons();
    }

    private void UpdateIcons()
    {
        var showSelectedIcon = Variant == ChipVariant.Filter && IsSelected;

        if (_selectedIcon is not null)
            _selectedIcon.IsVisible = showSelectedIcon;

        if (_leadingIcon is not null)
            _leadingIcon.IsVisible = !showSelectedIcon && !string.IsNullOrEmpty(LeadingIcon);

        if (_trailingIcon is not null)
            _trailingIcon.IsVisible = !string.IsNullOrEmpty(TrailingIcon);
    }

    private void UpdatePseudoClasses()
    {
        var variant = Variant;
        PseudoClasses.Set(":assist", variant == ChipVariant.Assist);
        PseudoClasses.Set(":filter", variant == ChipVariant.Filter);
        PseudoClasses.Set(":input", variant == ChipVariant.Input);
        PseudoClasses.Set(":suggestion", variant == ChipVariant.Suggestion);
        PseudoClasses.Set(":elevated", IsElevated);
        PseudoClasses.Set(":selected", IsSelected);
        UpdateIcons();
    }
}
