using System.Diagnostics;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Threading;

namespace MavUI.Controls;

/// <summary>
/// Material Design press ripple. Lives in a control template, follows the pointer of its
/// templated ancestor and paints expanding circles on top of the content.
/// </summary>
/// <remarks>
/// The control draws itself instead of animating child visuals: no animations, no transitions,
/// no per-frame object allocation, and nothing that a trimmer could not see through.
/// </remarks>
public class Ripple : Control
{
    /// <summary>Defines the <see cref="Fill"/> property.</summary>
    public static readonly StyledProperty<IBrush?> FillProperty =
        AvaloniaProperty.Register<Ripple, IBrush?>(nameof(Fill), Brushes.Black);

    private const double ExpandMilliseconds = 300;
    private const double FadeMilliseconds = 300;
    private const double PressOpacity = 0.12;

    private static readonly double TicksPerMillisecond = Stopwatch.Frequency / 1000d;

    private readonly List<Drop> _drops = [];
    private readonly DispatcherTimer _timer;
    private InputElement? _host;

    internal int ActiveDropCount => _drops.Count;

    internal string DebugHost => _host?.GetType().Name ?? "null";

    /// <summary>Creates the ripple.</summary>
    public Ripple()
    {
        IsHitTestVisible = false;
        ClipToBounds = true;

        _timer = new DispatcherTimer(TimeSpan.FromMilliseconds(16), DispatcherPriority.Render, OnTick);
    }

    /// <summary>Gets or sets the brush the ripple is painted with. Its alpha is controlled by the ripple.</summary>
    public IBrush? Fill
    {
        get => GetValue(FillProperty);
        set => SetValue(FillProperty, value);
    }

    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);

        // The ripple is not hit-testable, so it listens to the control it decorates.
        _host = FindHost();
        if (_host is null)
            return;

        _host.AddHandler(InputElement.PointerPressedEvent, OnPointerPressed, RoutingStrategies.Bubble, handledEventsToo: true);
        _host.AddHandler(InputElement.PointerReleasedEvent, OnPointerReleased, RoutingStrategies.Bubble, handledEventsToo: true);
        _host.AddHandler(InputElement.PointerCaptureLostEvent, OnPointerCaptureLost, RoutingStrategies.Bubble, handledEventsToo: true);
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        if (_host is not null)
        {
            _host.RemoveHandler(InputElement.PointerPressedEvent, OnPointerPressed);
            _host.RemoveHandler(InputElement.PointerReleasedEvent, OnPointerReleased);
            _host.RemoveHandler(InputElement.PointerCaptureLostEvent, OnPointerCaptureLost);
            _host = null;
        }

        _drops.Clear();
        _timer.Stop();
        base.OnDetachedFromVisualTree(e);
    }

    /// <inheritdoc />
    public override void Render(DrawingContext context)
    {
        base.Render(context);

        if (_drops.Count == 0)
            return;

        var now = Now();
        var brush = Fill ?? Brushes.Black;

        foreach (var drop in _drops)
        {
            var expand = drop.ExpandProgress(now);
            var alpha = drop.Opacity(now) * PressOpacity;
            if (alpha <= 0.001)
                continue;

            var radius = drop.MaxRadius * expand;
            if (radius <= 0.5)
                continue;

            using (context.PushOpacity(alpha))
                context.DrawEllipse(brush, null, drop.Center, radius, radius);
        }
    }

    private static double Now() => Stopwatch.GetTimestamp() / TicksPerMillisecond;

    private InputElement? FindHost()
    {
        // Inside a control template the first ancestor already has TemplatedParent set, and that
        // templated parent is the control the ripple decorates. Falling back to the nearest
        // input element keeps the ripple usable outside templates as well.
        InputElement? nearest = null;

        for (var parent = Parent; parent is not null; parent = parent.Parent)
        {
            if (parent is StyledElement { TemplatedParent: InputElement templated })
                return templated;

            nearest ??= parent as InputElement;
        }

        return nearest;
    }

    private void OnPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (_host is not { IsEffectivelyEnabled: true } || Bounds.Width <= 0 || Bounds.Height <= 0)
            return;

        var point = e.GetPosition(this);
        var farthest = new Point(
            Math.Max(point.X, Bounds.Width - point.X),
            Math.Max(point.Y, Bounds.Height - point.Y));

        _drops.Add(new Drop(point, Math.Sqrt((farthest.X * farthest.X) + (farthest.Y * farthest.Y)), Now()));

        if (!_timer.IsEnabled)
            _timer.Start();

        InvalidateVisual();
    }

    private void OnPointerReleased(object? sender, PointerReleasedEventArgs e) => ReleaseAll();

    private void OnPointerCaptureLost(object? sender, PointerCaptureLostEventArgs e) => ReleaseAll();

    private void ReleaseAll()
    {
        var now = Now();
        foreach (var drop in _drops)
            drop.Release(now);

        if (!_timer.IsEnabled)
            _timer.Start();
    }

    private void OnTick(object? sender, EventArgs e)
    {
        var now = Now();
        _drops.RemoveAll(drop => drop.IsFinished(now));

        if (_drops.Count == 0)
            _timer.Stop();

        InvalidateVisual();
    }

    private sealed class Drop(Point center, double maxRadius, double start)
    {
        private double? _released;

        internal Point Center { get; } = center;

        internal double MaxRadius { get; } = maxRadius;

        internal double ExpandProgress(double now)
        {
            var t = Math.Clamp((now - start) / ExpandMilliseconds, 0, 1);

            // Emphasized decelerate: fast first, gentle landing.
            var inverse = 1 - t;
            return 1 - (inverse * inverse * inverse);
        }

        internal double Opacity(double now)
        {
            if (_released is not { } released)
                return 1;

            var t = Math.Clamp((now - released) / FadeMilliseconds, 0, 1);
            return 1 - t;
        }

        internal void Release(double now) => _released ??= now;

        internal bool IsFinished(double now) =>
            now - start >= ExpandMilliseconds && _released is { } released && now - released >= FadeMilliseconds;
    }
}
