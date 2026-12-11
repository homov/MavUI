using System;
using System.Globalization;
using Avalonia;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;

namespace MavUI.Controls;

/// <summary>Material Design 3 badge size.</summary>
public enum BadgeVariant
{
    /// <summary>A bare six-pixel dot with no value.</summary>
    Dot,

    /// <summary>A compact badge with a single-line value.</summary>
    Small,

    /// <summary>A larger badge for values that need more room.</summary>
    Large,
}

/// <summary>Corner of the target where an attached badge is drawn.</summary>
public enum BadgePlacement
{
    /// <summary>Top trailing corner.</summary>
    TopEnd,

    /// <summary>Top leading corner.</summary>
    TopStart,

    /// <summary>Bottom trailing corner.</summary>
    BottomEnd,

    /// <summary>Bottom leading corner.</summary>
    BottomStart,
}

/// <summary>
/// Material Design 3 badge. Use it as a standalone control, or attach it to another control with
/// <see cref="TargetProperty"/>: <c>m:Badge.Target="{m:Badge Value=3}"</c>. An attached badge is
/// drawn in the adorner layer, so it is not clipped by the target.
/// </summary>
[PseudoClasses(":dot", ":small", ":large")]
public class Badge : TemplatedControl
{
    /// <summary>Defines the <see cref="Variant"/> property.</summary>
    public static readonly StyledProperty<BadgeVariant> VariantProperty =
        AvaloniaProperty.Register<Badge, BadgeVariant>(nameof(Variant));

    /// <summary>Defines the <see cref="Value"/> property.</summary>
    public static readonly StyledProperty<int> ValueProperty =
        AvaloniaProperty.Register<Badge, int>(nameof(Value));

    /// <summary>Defines the <see cref="MaxValue"/> property.</summary>
    public static readonly StyledProperty<int> MaxValueProperty =
        AvaloniaProperty.Register<Badge, int>(nameof(MaxValue), 999);

    /// <summary>Defines the <see cref="Placement"/> property.</summary>
    public static readonly StyledProperty<BadgePlacement> PlacementProperty =
        AvaloniaProperty.Register<Badge, BadgePlacement>(nameof(Placement));

    /// <summary>
    /// Defines the attached target property. Set it on a control to draw the badge over that control.
    /// </summary>
    public static readonly AttachedProperty<Badge?> TargetProperty =
        AvaloniaProperty.RegisterAttached<Badge, Control, Badge?>("Target");

    static Badge()
    {
        VariantProperty.Changed.AddClassHandler<Badge>(static (badge, _) => badge.UpdateState());
        ValueProperty.Changed.AddClassHandler<Badge>(static (badge, _) => badge.UpdateState());
        MaxValueProperty.Changed.AddClassHandler<Badge>(static (badge, _) => badge.UpdateState());
        TargetProperty.Changed.AddClassHandler<Control>(static (target, change) => UpdateTarget(target, change));
    }

    /// <summary>Gets or sets the badge size.</summary>
    public BadgeVariant Variant
    {
        get => GetValue(VariantProperty);
        set => SetValue(VariantProperty, value);
    }

    /// <summary>Gets or sets the number drawn in the badge.</summary>
    public int Value
    {
        get => GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    /// <summary>Gets or sets the value above which the badge shows as <c>MaxValue+</c>.</summary>
    public int MaxValue
    {
        get => GetValue(MaxValueProperty);
        set => SetValue(MaxValueProperty, value);
    }

    /// <summary>Gets or sets the corner used when the badge is attached to a target.</summary>
    public BadgePlacement Placement
    {
        get => GetValue(PlacementProperty);
        set => SetValue(PlacementProperty, value);
    }

    /// <summary>Gets the badge attached to a control.</summary>
    public static Badge? GetTarget(Control target) => target.GetValue(TargetProperty);

    /// <summary>Attaches a badge to a control.</summary>
    public static void SetTarget(Control target, Badge? value) => target.SetValue(TargetProperty, value);

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(Badge);

    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer() => new BadgeAutomationPeer(this);

    private Border? _pill;
    private TextBlock? _text;

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        _pill = e.NameScope.Find<Border>("PART_Pill");
        _text = e.NameScope.Find<TextBlock>("PART_Text");
        UpdateState();
    }

    private static void UpdateTarget(Control target, AvaloniaPropertyChangedEventArgs change)
    {
        if (change.NewValue is Badge badge)
        {
            var adorner = new BadgeAdorner(badge);
            AdornerLayer.SetIsClipEnabled(adorner, false);
            AdornerLayer.SetAdorner(target, adorner);
        }
        else
        {
            AdornerLayer.SetAdorner(target, null);
        }
    }

    private void UpdateState()
    {
        var variant = Variant;
        PseudoClasses.Set(":dot", variant == BadgeVariant.Dot);
        PseudoClasses.Set(":small", variant == BadgeVariant.Small);
        PseudoClasses.Set(":large", variant == BadgeVariant.Large);

        if (_pill is not null)
            _pill.IsVisible = variant == BadgeVariant.Dot || Value > 0;

        if (_text is not null)
        {
            _text.IsVisible = variant != BadgeVariant.Dot;
            _text.Text = Value > MaxValue
                ? string.Create(CultureInfo.CurrentCulture, $"{MaxValue}+")
                : Value.ToString(CultureInfo.CurrentCulture);
        }
    }
}

/// <summary>
/// Full-size adorner that keeps a badge at a corner of the adorned control. The badge centres on
/// the corner, matching the Material Design overlap.
/// </summary>
internal sealed class BadgeAdorner : Panel
{
    private readonly Badge _badge;

    public BadgeAdorner(Badge badge)
    {
        _badge = badge;

        if (badge.Parent is not null)
            ((ISetLogicalParent)badge).SetParent(null);

        Children.Add(badge);
        badge.PropertyChanged += OnBadgePropertyChanged;
    }

    /// <inheritdoc />
    protected override Size MeasureOverride(Size availableSize)
    {
        _badge.Measure(Size.Infinity);
        return double.IsInfinity(availableSize.Width) || double.IsInfinity(availableSize.Height)
            ? _badge.DesiredSize
            : availableSize;
    }

    /// <inheritdoc />
    protected override Size ArrangeOverride(Size finalSize)
    {
        var width = _badge.DesiredSize.Width;
        var height = _badge.DesiredSize.Height;

        var x = _badge.Placement is BadgePlacement.TopEnd or BadgePlacement.BottomEnd
            ? finalSize.Width - width / 2
            : -width / 2;

        var y = _badge.Placement is BadgePlacement.TopEnd or BadgePlacement.TopStart
            ? -height / 2
            : finalSize.Height - height / 2;

        _badge.Arrange(new Rect(x, y, width, height));
        return finalSize;
    }

    private void OnBadgePropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Property == Badge.PlacementProperty)
            InvalidateArrange();
    }
}
