using System;
using Avalonia;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Ellipse = Avalonia.Controls.Shapes.Ellipse;
using Path = Avalonia.Controls.Shapes.Path;

namespace MavUI.Controls;

/// <summary>Material Design 3 progress indicator shape.</summary>
public enum ProgressIndicatorShape
{
    /// <summary>A horizontal bar.</summary>
    Linear,

    /// <summary>A circular ring.</summary>
    Circular,
}

/// <summary>
/// Material Design 3 progress indicator. Determinate mode follows <see cref="RangeBase.Value"/>
/// between <see cref="RangeBase.Minimum"/> and <see cref="RangeBase.Maximum"/>; indeterminate mode
/// animates a segment until <see cref="IsIndeterminate"/> is cleared.
/// </summary>
[PseudoClasses(":linear", ":circular", ":determinate", ":indeterminate")]
public class ProgressIndicator : RangeBase
{
    /// <summary>Defines the <see cref="Shape"/> property.</summary>
    public static readonly StyledProperty<ProgressIndicatorShape> ShapeProperty =
        AvaloniaProperty.Register<ProgressIndicator, ProgressIndicatorShape>(nameof(Shape));

    /// <summary>Defines the <see cref="IsIndeterminate"/> property.</summary>
    public static readonly StyledProperty<bool> IsIndeterminateProperty =
        AvaloniaProperty.Register<ProgressIndicator, bool>(nameof(IsIndeterminate));

    /// <summary>Defines the <see cref="ShowTrack"/> property.</summary>
    public static readonly StyledProperty<bool> ShowTrackProperty =
        AvaloniaProperty.Register<ProgressIndicator, bool>(nameof(ShowTrack), true);

    /// <summary>Defines the <see cref="ShowStopIndicator"/> property.</summary>
    public static readonly StyledProperty<bool> ShowStopIndicatorProperty =
        AvaloniaProperty.Register<ProgressIndicator, bool>(nameof(ShowStopIndicator), true);

    private readonly DispatcherTimer _timer;
    private Grid? _linear;
    private Grid? _linearColumns;
    private Border? _indeterminateBar;
    private Border? _stopIndicator;
    private Panel? _circular;
    private Path? _circularArc;
    private Ellipse? _circularTrack;
    private readonly RotateTransform _rotate = new();
    private double _phase;

    /// <summary>Initializes a new instance of the <see cref="ProgressIndicator"/> class.</summary>
    public ProgressIndicator()
    {
        _timer = new DispatcherTimer(DispatcherPriority.Render)
        {
            Interval = TimeSpan.FromMilliseconds(16),
        };
        _timer.Tick += OnTick;
    }

    static ProgressIndicator()
    {
        ValueProperty.Changed.AddClassHandler<ProgressIndicator>(static (indicator, _) => indicator.UpdateVisuals());
        MinimumProperty.Changed.AddClassHandler<ProgressIndicator>(static (indicator, _) => indicator.UpdateVisuals());
        MaximumProperty.Changed.AddClassHandler<ProgressIndicator>(static (indicator, _) => indicator.UpdateVisuals());
        ShapeProperty.Changed.AddClassHandler<ProgressIndicator>(static (indicator, _) => indicator.UpdateState());
        IsIndeterminateProperty.Changed.AddClassHandler<ProgressIndicator>(static (indicator, _) => indicator.UpdateState());
        ShowTrackProperty.Changed.AddClassHandler<ProgressIndicator>(static (indicator, _) => indicator.UpdateVisuals());
        ShowStopIndicatorProperty.Changed.AddClassHandler<ProgressIndicator>(static (indicator, _) => indicator.UpdateVisuals());
    }

    /// <summary>Gets or sets whether the indicator is linear or circular.</summary>
    public ProgressIndicatorShape Shape
    {
        get => GetValue(ShapeProperty);
        set => SetValue(ShapeProperty, value);
    }

    /// <summary>Gets or sets whether progress is unknown and animated.</summary>
    public bool IsIndeterminate
    {
        get => GetValue(IsIndeterminateProperty);
        set => SetValue(IsIndeterminateProperty, value);
    }

    /// <summary>Gets or sets whether the unfilled track is drawn.</summary>
    public bool ShowTrack
    {
        get => GetValue(ShowTrackProperty);
        set => SetValue(ShowTrackProperty, value);
    }

    /// <summary>Gets or sets whether the linear stop indicator is drawn.</summary>
    public bool ShowStopIndicator
    {
        get => GetValue(ShowStopIndicatorProperty);
        set => SetValue(ShowStopIndicatorProperty, value);
    }

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(ProgressIndicator);

    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer() => new ProgressIndicatorAutomationPeer(this);

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);

        if (_circular is not null)
            _circular.SizeChanged -= OnCircularSizeChanged;

        _linear = e.NameScope.Find<Grid>("PART_Linear");
        _linearColumns = e.NameScope.Find<Grid>("PART_LinearColumns");
        _indeterminateBar = e.NameScope.Find<Border>("PART_IndeterminateBar");
        _stopIndicator = e.NameScope.Find<Border>("PART_StopIndicator");
        _circular = e.NameScope.Find<Panel>("PART_Circular");
        _circularArc = e.NameScope.Find<Path>("PART_CircularArc");
        _circularTrack = e.NameScope.Find<Ellipse>("PART_CircularTrack");

        if (_circular is not null)
            _circular.SizeChanged += OnCircularSizeChanged;

        if (_circularArc is not null)
        {
            _circularArc.RenderTransform = _rotate;
            _circularArc.RenderTransformOrigin = RelativePoint.Center;
        }

        UpdateState();
    }

    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        UpdateTimer();
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);
        _timer.Stop();
    }

    private void OnCircularSizeChanged(object? sender, SizeChangedEventArgs e) => UpdateCircular();

    private void OnTick(object? sender, EventArgs e)
    {
        _phase = (_phase + 0.012) % 1;

        if (Shape == ProgressIndicatorShape.Linear)
        {
            UpdateLinearIndeterminate();
        }
        else
        {
            _rotate.Angle = _phase * 360;
        }
    }

    private void UpdateState()
    {
        var linear = Shape == ProgressIndicatorShape.Linear;
        var indeterminate = IsIndeterminate;

        PseudoClasses.Set(":linear", linear);
        PseudoClasses.Set(":circular", !linear);
        PseudoClasses.Set(":indeterminate", indeterminate);
        PseudoClasses.Set(":determinate", !indeterminate);

        UpdateTimer();
        UpdateVisuals();
    }

    private void UpdateTimer()
    {
        if (IsIndeterminate && this.IsAttachedToVisualTree())
        {
            if (!_timer.IsEnabled)
                _timer.Start();
        }
        else
        {
            _timer.Stop();
        }
    }

    private void UpdateVisuals()
    {
        var range = Maximum - Minimum;
        var fraction = range > 0 ? Math.Clamp((Value - Minimum) / range, 0, 1) : 0;

        UpdateLinear(fraction);
        UpdateCircular();

        if (_indeterminateBar is not null)
            _indeterminateBar.IsVisible = IsIndeterminate && Shape == ProgressIndicatorShape.Linear;

        if (_stopIndicator is not null)
        {
            _stopIndicator.IsVisible =
                !IsIndeterminate && Shape == ProgressIndicatorShape.Linear && ShowStopIndicator;
        }

        if (_circularTrack is not null)
            _circularTrack.IsVisible = ShowTrack;
    }

    private void UpdateLinear(double fraction)
    {
        if (_linearColumns is not null)
        {
            _linearColumns.IsVisible = !IsIndeterminate;

            if (_linearColumns.ColumnDefinitions is { Count: 2 } columns)
            {
                columns[0].Width = new GridLength(fraction, GridUnitType.Star);
                columns[1].Width = new GridLength(Math.Max(0, 1 - fraction), GridUnitType.Star);
            }
        }

        if (IsIndeterminate)
            UpdateLinearIndeterminate();
    }

    private void UpdateLinearIndeterminate()
    {
        if (_indeterminateBar is null || _linear is null)
            return;

        var width = _linear.Bounds.Width;
        if (width <= 0)
            return;

        var segment = Math.Max(24, width * 0.35);
        var x = -segment + _phase * (width + segment);

        _indeterminateBar.Width = segment;
        _indeterminateBar.Margin = new Thickness(x, 0, 0, 0);
    }

    private void UpdateCircular()
    {
        if (_circularArc is null)
            return;

        if (IsIndeterminate)
        {
            _circularArc.Data = BuildArc(0.75);
            return;
        }

        var range = Maximum - Minimum;
        var fraction = range > 0 ? Math.Clamp((Value - Minimum) / range, 0, 1) : 0;

        _circularArc.Data = fraction <= 0 ? null : BuildArc(fraction);
    }

    private Geometry? BuildArc(double fraction)
    {
        if (_circular is null)
            return null;

        var width = _circular.Bounds.Width;
        var height = _circular.Bounds.Height;

        if (width <= 0 || height <= 0)
            return null;

        var thickness = _circularArc?.StrokeThickness ?? 4;
        var radius = Math.Max(1, (Math.Min(width, height) - thickness) / 2);
        var center = new Point(width / 2, height / 2);

        if (fraction >= 0.9999)
            return new EllipseGeometry(new Rect(center.X - radius, center.Y - radius, radius * 2, radius * 2));

        var sweep = Math.Clamp(fraction, 0, 1) * 360;
        var start = PointOnCircle(center, radius, -90);
        var end = PointOnCircle(center, radius, -90 + sweep);

        var geometry = new StreamGeometry();
        using (var context = geometry.Open())
        {
            context.BeginFigure(start, false);
            context.ArcTo(end, new Size(radius, radius), 0, sweep > 180, SweepDirection.Clockwise);
        }

        return geometry;
    }

    private static Point PointOnCircle(Point center, double radius, double degrees)
    {
        var radians = degrees * Math.PI / 180;
        return new Point(center.X + radius * Math.Cos(radians), center.Y + radius * Math.Sin(radians));
    }
}
