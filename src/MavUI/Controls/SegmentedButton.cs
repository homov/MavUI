using System.Collections;
using Avalonia;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;

namespace MavUI.Controls;

/// <summary>Selection behavior for <see cref="SegmentedButton"/>.</summary>
public enum SegmentedButtonMode
{
    /// <summary>Only one segment may be selected.</summary>
    Single,

    /// <summary>Multiple segments may be selected.</summary>
    Multi,
}

/// <summary>
/// Material Design 3 segmented button row.
/// </summary>
[PseudoClasses(":single", ":multi")]
public class SegmentedButton : ItemsControl
{
    /// <summary>Defines the <see cref="Mode"/> property.</summary>
    public static readonly StyledProperty<SegmentedButtonMode> ModeProperty =
        AvaloniaProperty.Register<SegmentedButton, SegmentedButtonMode>(nameof(Mode));

    /// <summary>Defines the <see cref="SelectedIndex"/> property.</summary>
    public static readonly StyledProperty<int> SelectedIndexProperty =
        AvaloniaProperty.Register<SegmentedButton, int>(nameof(SelectedIndex), -1);

    /// <summary>Defines the <see cref="SelectedIndices"/> property.</summary>
    public static readonly StyledProperty<IList?> SelectedIndicesProperty =
        AvaloniaProperty.Register<SegmentedButton, IList?>(nameof(SelectedIndices));

    static SegmentedButton()
    {
        ModeProperty.Changed.AddClassHandler<SegmentedButton>(static (control, _) => control.UpdatePseudoClasses());
        SelectedIndexProperty.Changed.AddClassHandler<SegmentedButton>(static (control, _) => control.SyncFromSelectedIndex());
    }

    /// <summary>Gets or sets the selection mode.</summary>
    public SegmentedButtonMode Mode
    {
        get => GetValue(ModeProperty);
        set => SetValue(ModeProperty, value);
    }

    /// <summary>Gets or sets the selected segment index in single-select mode.</summary>
    public int SelectedIndex
    {
        get => GetValue(SelectedIndexProperty);
        set => SetValue(SelectedIndexProperty, value);
    }

    /// <summary>Gets or sets selected indices in multi-select mode.</summary>
    public IList? SelectedIndices
    {
        get => GetValue(SelectedIndicesProperty);
        set => SetValue(SelectedIndicesProperty, value);
    }

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(SegmentedButton);

    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer() => new SegmentedButtonAutomationPeer(this);

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        UpdatePseudoClasses();
    }

    /// <inheritdoc />
    protected override bool NeedsContainerOverride(object? item, int index, out object? recycleKey)
    {
        recycleKey = null;
        return item is not SegmentedButtonItem;
    }

    /// <inheritdoc />
    protected override Control CreateContainerForItemOverride(object? item, int index, object? recycleKey) =>
        new SegmentedButtonItem();

    /// <inheritdoc />
    protected override void PrepareContainerForItemOverride(Control container, object? item, int index)
    {
        base.PrepareContainerForItemOverride(container, item, index);

        if (container is SegmentedButtonItem segment)
        {
            if (segment.Content is null && item is not Control)
                segment.Content = item?.ToString();

            segment.Click -= OnSegmentClick;
            segment.Click += OnSegmentClick;
            segment.IsSelected = index == SelectedIndex;
        }
    }

    /// <inheritdoc />
    protected override void ClearContainerForItemOverride(Control container)
    {
        if (container is SegmentedButtonItem segment)
            segment.Click -= OnSegmentClick;

        base.ClearContainerForItemOverride(container);
    }

    private void OnSegmentClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (sender is not SegmentedButtonItem segment)
            return;

        var index = IndexFromContainer(segment);
        if (index < 0)
            return;

        if (Mode == SegmentedButtonMode.Single)
        {
            for (var i = 0; i < ItemCount; i++)
            {
                if (ContainerFromIndex(i) is SegmentedButtonItem other)
                    other.IsSelected = ReferenceEquals(other, segment);
            }

            SetCurrentValue(SelectedIndexProperty, index);
        }
        else
        {
            segment.IsSelected = !segment.IsSelected;
            var selected = new ArrayList();
            for (var i = 0; i < ItemCount; i++)
            {
                if (ContainerFromIndex(i) is SegmentedButtonItem other && other.IsSelected)
                    selected.Add(IndexFromContainer(other));
            }

            SetCurrentValue(SelectedIndicesProperty, selected);
        }
    }

    private void SyncFromSelectedIndex()
    {
        for (var i = 0; i < ItemCount; i++)
        {
            if (ContainerFromIndex(i) is SegmentedButtonItem segment)
                segment.IsSelected = IndexFromContainer(segment) == SelectedIndex;
        }
    }

    private void UpdatePseudoClasses()
    {
        PseudoClasses.Set(":single", Mode == SegmentedButtonMode.Single);
        PseudoClasses.Set(":multi", Mode == SegmentedButtonMode.Multi);
    }
}

/// <summary>A single segment inside <see cref="SegmentedButton"/>.</summary>
[PseudoClasses(":selected")]
public class SegmentedButtonItem : Avalonia.Controls.Button
{
    /// <summary>Defines the <see cref="IsSelected"/> property.</summary>
    public static readonly StyledProperty<bool> IsSelectedProperty =
        AvaloniaProperty.Register<SegmentedButtonItem, bool>(nameof(IsSelected));

    static SegmentedButtonItem()
    {
        IsSelectedProperty.Changed.AddClassHandler<SegmentedButtonItem>(static (item, _) =>
            item.PseudoClasses.Set(":selected", item.IsSelected));
    }

    /// <summary>Gets or sets whether the segment is selected.</summary>
    public bool IsSelected
    {
        get => GetValue(IsSelectedProperty);
        set => SetValue(IsSelectedProperty, value);
    }

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(SegmentedButtonItem);
}
