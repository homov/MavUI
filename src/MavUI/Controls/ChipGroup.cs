using System.Collections;
using Avalonia;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;

namespace MavUI.Controls;

/// <summary>Selection behavior for <see cref="ChipGroup"/>.</summary>
public enum ChipGroupSelectionMode
{
    /// <summary>Only one chip may be selected.</summary>
    Single,

    /// <summary>Multiple chips may be selected.</summary>
    Multi,
}

/// <summary>
/// Groups <see cref="Chip"/> controls and manages single or multiple selection.
/// </summary>
[PseudoClasses(":single", ":multi")]
public class ChipGroup : ItemsControl
{
    /// <summary>Defines the <see cref="SelectionMode"/> property.</summary>
    public static readonly StyledProperty<ChipGroupSelectionMode> SelectionModeProperty =
        AvaloniaProperty.Register<ChipGroup, ChipGroupSelectionMode>(nameof(SelectionMode));

    /// <summary>Defines the <see cref="SelectedItem"/> property.</summary>
    public static readonly StyledProperty<object?> SelectedItemProperty =
        AvaloniaProperty.Register<ChipGroup, object?>(nameof(SelectedItem));

    /// <summary>Defines the <see cref="SelectedItems"/> property.</summary>
    public static readonly StyledProperty<IList?> SelectedItemsProperty =
        AvaloniaProperty.Register<ChipGroup, IList?>(nameof(SelectedItems));

    static ChipGroup()
    {
        SelectionModeProperty.Changed.AddClassHandler<ChipGroup>(static (group, _) => group.UpdatePseudoClasses());
    }

    /// <summary>Gets or sets the selection mode.</summary>
    public ChipGroupSelectionMode SelectionMode
    {
        get => GetValue(SelectionModeProperty);
        set => SetValue(SelectionModeProperty, value);
    }

    /// <summary>Gets or sets the selected item in single-selection mode.</summary>
    public object? SelectedItem
    {
        get => GetValue(SelectedItemProperty);
        set => SetValue(SelectedItemProperty, value);
    }

    /// <summary>Gets or sets the selected items in multi-selection mode.</summary>
    public IList? SelectedItems
    {
        get => GetValue(SelectedItemsProperty);
        set => SetValue(SelectedItemsProperty, value);
    }

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(ChipGroup);

    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer() => new ChipGroupAutomationPeer(this);

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        UpdatePseudoClasses();
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == SelectedItemProperty && SelectionMode == ChipGroupSelectionMode.Single)
            SyncSelectionFromSelectedItem();
    }

    /// <inheritdoc />
    protected override bool NeedsContainerOverride(object? item, int index, out object? recycleKey)
    {
        recycleKey = null;
        return item is not Chip;
    }

    /// <inheritdoc />
    protected override Control CreateContainerForItemOverride(object? item, int index, object? recycleKey) =>
        new Chip();

    /// <inheritdoc />
    protected override void PrepareContainerForItemOverride(Control container, object? item, int index)
    {
        base.PrepareContainerForItemOverride(container, item, index);

        if (container is Chip chip)
        {
            if (chip.Content is null && item is not Control)
                chip.Label ??= item?.ToString();

            chip.Click -= OnChipClick;
            chip.Click += OnChipClick;
        }
    }

    /// <inheritdoc />
    protected override void ClearContainerForItemOverride(Control container)
    {
        if (container is Chip chip)
            chip.Click -= OnChipClick;

        base.ClearContainerForItemOverride(container);
    }

    private void OnChipClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (sender is not Chip chip)
            return;

        if (SelectionMode == ChipGroupSelectionMode.Single)
        {
            for (var i = 0; i < ItemCount; i++)
            {
                if (ContainerFromIndex(i) is Chip other && !ReferenceEquals(other, chip))
                    other.IsSelected = false;
            }

            chip.IsSelected = true;
            SetCurrentValue(SelectedItemProperty, ItemFromContainer(chip));
        }
        else
        {
            var selected = new ArrayList();
            for (var i = 0; i < ItemCount; i++)
            {
                if (ContainerFromIndex(i) is Chip other && other.IsSelected)
                    selected.Add(ItemFromContainer(other) ?? other);
            }

            SetCurrentValue(SelectedItemsProperty, selected);
        }
    }

    private void SyncSelectionFromSelectedItem()
    {
        for (var i = 0; i < ItemCount; i++)
        {
            if (ContainerFromIndex(i) is Chip chip)
            {
                var item = ItemFromContainer(chip);
                chip.IsSelected = Equals(item, SelectedItem);
            }
        }
    }

    private void UpdatePseudoClasses()
    {
        PseudoClasses.Set(":single", SelectionMode == ChipGroupSelectionMode.Single);
        PseudoClasses.Set(":multi", SelectionMode == ChipGroupSelectionMode.Multi);
    }
}
