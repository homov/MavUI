using System.Collections;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Automation.Peers;
using Avalonia.Controls.Primitives;

namespace MavUI.Controls;

/// <summary>Layout mode for <see cref="ButtonGroup"/>.</summary>
public enum ButtonGroupMode
{
    /// <summary>Buttons act independently.</summary>
    Standard,

    /// <summary>Buttons behave as a connected selection group.</summary>
    Connected,
}

/// <summary>Selection behavior for a connected <see cref="ButtonGroup"/>.</summary>
public enum ButtonGroupSelectionMode
{
    /// <summary>Only one button may be selected.</summary>
    Single,

    /// <summary>Multiple buttons may be selected.</summary>
    Multi,
}

/// <summary>
/// Material Design 3 button group. Buttons can be arranged as a standard or connected group.
/// </summary>
[PseudoClasses(":standard", ":connected")]
public class ButtonGroup : ItemsControl
{
    /// <summary>Defines the <see cref="Mode"/> property.</summary>
    public static readonly StyledProperty<ButtonGroupMode> ModeProperty =
        AvaloniaProperty.Register<ButtonGroup, ButtonGroupMode>(nameof(Mode));

    /// <summary>Defines the <see cref="SelectionMode"/> property.</summary>
    public static readonly StyledProperty<ButtonGroupSelectionMode> SelectionModeProperty =
        AvaloniaProperty.Register<ButtonGroup, ButtonGroupSelectionMode>(nameof(SelectionMode));

    /// <summary>Defines the <see cref="SelectedIndex"/> property.</summary>
    public static readonly StyledProperty<int> SelectedIndexProperty =
        AvaloniaProperty.Register<ButtonGroup, int>(nameof(SelectedIndex), -1);

    static ButtonGroup()
    {
        ModeProperty.Changed.AddClassHandler<ButtonGroup>(static (group, _) => group.UpdatePseudoClasses());
        SelectionModeProperty.Changed.AddClassHandler<ButtonGroup>(static (group, _) => group.UpdatePseudoClasses());
    }

    /// <summary>Gets or sets the layout mode.</summary>
    public ButtonGroupMode Mode
    {
        get => GetValue(ModeProperty);
        set => SetValue(ModeProperty, value);
    }

    /// <summary>Gets or sets the selection mode used by connected groups.</summary>
    public ButtonGroupSelectionMode SelectionMode
    {
        get => GetValue(SelectionModeProperty);
        set => SetValue(SelectionModeProperty, value);
    }

    /// <summary>Gets or sets the selected index.</summary>
    public int SelectedIndex
    {
        get => GetValue(SelectedIndexProperty);
        set => SetValue(SelectedIndexProperty, value);
    }

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(ButtonGroup);

    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer() => new ButtonGroupAutomationPeer(this);

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        UpdatePseudoClasses();
    }

    private void UpdatePseudoClasses()
    {
        PseudoClasses.Set(":standard", Mode == ButtonGroupMode.Standard);
        PseudoClasses.Set(":connected", Mode == ButtonGroupMode.Connected);
    }
}
