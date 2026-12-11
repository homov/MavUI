using System.Collections;
using Avalonia;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;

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
/// In connected mode, <see cref="ToggleButton"/> children participate in single/multi selection.
/// </summary>
[PseudoClasses(":standard", ":connected", ":single", ":multi")]
public class ButtonGroup : ItemsControl
{
    private static readonly CornerRadius ConnectedMiddleRadius = new(8);
    private static readonly CornerRadius ConnectedLeadingRadiusLtr = new(9999, 8, 8, 9999);
    private static readonly CornerRadius ConnectedTrailingRadiusLtr = new(8, 9999, 9999, 8);

    /// <summary>Defines the <see cref="Mode"/> property.</summary>
    public static readonly StyledProperty<ButtonGroupMode> ModeProperty =
        AvaloniaProperty.Register<ButtonGroup, ButtonGroupMode>(nameof(Mode));

    /// <summary>Defines the <see cref="SelectionMode"/> property.</summary>
    public static readonly StyledProperty<ButtonGroupSelectionMode> SelectionModeProperty =
        AvaloniaProperty.Register<ButtonGroup, ButtonGroupSelectionMode>(nameof(SelectionMode));

    /// <summary>Defines the <see cref="SelectedIndex"/> property.</summary>
    public static readonly StyledProperty<int> SelectedIndexProperty =
        AvaloniaProperty.Register<ButtonGroup, int>(nameof(SelectedIndex), -1);

    /// <summary>Defines the <see cref="SelectedIndices"/> property.</summary>
    public static readonly StyledProperty<IList?> SelectedIndicesProperty =
        AvaloniaProperty.Register<ButtonGroup, IList?>(nameof(SelectedIndices));

    static ButtonGroup()
    {
        ModeProperty.Changed.AddClassHandler<ButtonGroup>(static (group, _) =>
        {
            group.UpdatePseudoClasses();
            group.SyncSelection();
            group.UpdateConnectedShapes();
        });
        SelectionModeProperty.Changed.AddClassHandler<ButtonGroup>(static (group, _) =>
        {
            group.UpdatePseudoClasses();
            group.SyncSelection();
        });
        SelectedIndexProperty.Changed.AddClassHandler<ButtonGroup>(static (group, _) => group.SyncSelectionFromIndex());
        SelectedIndicesProperty.Changed.AddClassHandler<ButtonGroup>(static (group, _) => group.SyncSelectionFromIndices());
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

    /// <summary>Gets or sets the selected index in single-selection mode.</summary>
    public int SelectedIndex
    {
        get => GetValue(SelectedIndexProperty);
        set => SetValue(SelectedIndexProperty, value);
    }

    /// <summary>Gets or sets selected indices in multi-selection mode.</summary>
    public IList? SelectedIndices
    {
        get => GetValue(SelectedIndicesProperty);
        set => SetValue(SelectedIndicesProperty, value);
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
        UpdateConnectedShapes();
    }

    /// <inheritdoc />
    protected override void OnLoaded(RoutedEventArgs e)
    {
        base.OnLoaded(e);
        UpdateConnectedShapes();
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == FlowDirectionProperty)
            UpdateConnectedShapes();
    }

    /// <inheritdoc />
    protected override bool NeedsContainerOverride(object? item, int index, out object? recycleKey)
    {
        recycleKey = null;
        return false;
    }

    /// <inheritdoc />
    protected override void PrepareContainerForItemOverride(Control container, object? item, int index)
    {
        base.PrepareContainerForItemOverride(container, item, index);

        if (container is ToggleButton toggle)
        {
            toggle.Click -= OnToggleButtonClick;
            toggle.Click += OnToggleButtonClick;

            if (SelectionMode == ButtonGroupSelectionMode.Single)
                toggle.IsChecked = index == SelectedIndex;
            else if (SelectedIndices is { } selected)
                toggle.IsChecked = selected.Contains(index);
        }

        UpdateConnectedShapes();
    }

    /// <inheritdoc />
    protected override void ClearContainerForItemOverride(Control container)
    {
        if (container is ToggleButton toggle)
            toggle.Click -= OnToggleButtonClick;

        if (container is TemplatedControl tc)
            tc.ClearValue(TemplatedControl.CornerRadiusProperty);

        base.ClearContainerForItemOverride(container);
        UpdateConnectedShapes();
    }

    private void OnToggleButtonClick(object? sender, RoutedEventArgs e)
    {
        if (Mode != ButtonGroupMode.Connected || sender is not ToggleButton toggle)
            return;

        var index = IndexFromContainer(toggle);
        if (index < 0)
            return;

        if (SelectionMode == ButtonGroupSelectionMode.Single)
        {
            for (var i = 0; i < ItemCount; i++)
            {
                if (ContainerFromIndex(i) is ToggleButton other)
                    other.IsChecked = ReferenceEquals(other, toggle);
            }

            SetCurrentValue(SelectedIndexProperty, index);
        }
        else
        {
            // ToggleButton already toggled itself on click; collect selected.
            var selected = new ArrayList();
            for (var i = 0; i < ItemCount; i++)
            {
                if (ContainerFromIndex(i) is ToggleButton other && other.IsChecked == true)
                    selected.Add(i);
            }

            SetCurrentValue(SelectedIndicesProperty, selected);
        }
    }

    private void SyncSelection()
    {
        if (SelectionMode == ButtonGroupSelectionMode.Single)
            SyncSelectionFromIndex();
        else
            SyncSelectionFromIndices();
    }

    private void SyncSelectionFromIndex()
    {
        if (Mode != ButtonGroupMode.Connected || SelectionMode != ButtonGroupSelectionMode.Single)
            return;

        var selectedIndex = SelectedIndex;
        for (var i = 0; i < ItemCount; i++)
        {
            if (ContainerFromIndex(i) is ToggleButton toggle)
                toggle.IsChecked = i == selectedIndex;
        }

        UpdateConnectedShapes();
    }

    private void SyncSelectionFromIndices()
    {
        if (Mode != ButtonGroupMode.Connected || SelectionMode != ButtonGroupSelectionMode.Multi)
            return;

        var selected = SelectedIndices;
        for (var i = 0; i < ItemCount; i++)
        {
            if (ContainerFromIndex(i) is ToggleButton toggle)
                toggle.IsChecked = selected?.Contains(i) == true;
        }

        UpdateConnectedShapes();
    }

    private void UpdateConnectedShapes()
    {
        var connected = Mode == ButtonGroupMode.Connected;
        var rtl = FlowDirection == Avalonia.Media.FlowDirection.RightToLeft;
        var count = ItemCount;

        for (var i = 0; i < count; i++)
        {
            if (ContainerFromIndex(i) is not TemplatedControl tc)
                continue;

            if (!connected || count <= 1)
            {
                tc.ClearValue(TemplatedControl.CornerRadiusProperty);
                continue;
            }

            var isFirst = i == 0;
            var isLast = i == count - 1;
            var isSelected = tc is ToggleButton { IsChecked: true };

            CornerRadius radius;
            if (isSelected)
                radius = new CornerRadius(9999);
            else if (isFirst)
                radius = rtl ? ConnectedTrailingRadiusLtr : ConnectedLeadingRadiusLtr;
            else if (isLast)
                radius = rtl ? ConnectedLeadingRadiusLtr : ConnectedTrailingRadiusLtr;
            else
                radius = ConnectedMiddleRadius;

            tc.SetValue(TemplatedControl.CornerRadiusProperty, radius, Avalonia.Data.BindingPriority.LocalValue);
        }
    }

    private void UpdatePseudoClasses()
    {
        PseudoClasses.Set(":standard", Mode == ButtonGroupMode.Standard);
        PseudoClasses.Set(":connected", Mode == ButtonGroupMode.Connected);
        PseudoClasses.Set(":single", SelectionMode == ButtonGroupSelectionMode.Single);
        PseudoClasses.Set(":multi", SelectionMode == ButtonGroupSelectionMode.Multi);
    }
}
