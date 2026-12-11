using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace MavUI.Controls;

/// <summary>
/// Focus indicator drawn outside the control surface. It is visible only for keyboard focus,
/// so a mouse click does not leave a ring behind.
/// </summary>
public class FocusRing : Control
{
    /// <summary>Defines the <see cref="Stroke"/> property.</summary>
    public static readonly StyledProperty<IBrush?> StrokeProperty =
        AvaloniaProperty.Register<FocusRing, IBrush?>(nameof(Stroke));

    /// <summary>Defines the <see cref="Thickness"/> property.</summary>
    public static readonly StyledProperty<double> ThicknessProperty =
        AvaloniaProperty.Register<FocusRing, double>(nameof(Thickness), defaultValue: 3d);

    /// <summary>Defines the <see cref="Offset"/> property.</summary>
    public static readonly StyledProperty<double> OffsetProperty =
        AvaloniaProperty.Register<FocusRing, double>(nameof(Offset), defaultValue: 2d);

    /// <summary>Defines the <see cref="Radius"/> property.</summary>
    public static readonly StyledProperty<CornerRadius> RadiusProperty =
        AvaloniaProperty.Register<FocusRing, CornerRadius>(nameof(Radius));

    /// <summary>Gets or sets the ring colour.</summary>
    public IBrush? Stroke
    {
        get => GetValue(StrokeProperty);
        set => SetValue(StrokeProperty, value);
    }

    /// <summary>Gets or sets the ring thickness in logical pixels.</summary>
    public double Thickness
    {
        get => GetValue(ThicknessProperty);
        set => SetValue(ThicknessProperty, value);
    }

    /// <summary>Gets or sets the gap between the control edge and the ring.</summary>
    public double Offset
    {
        get => GetValue(OffsetProperty);
        set => SetValue(OffsetProperty, value);
    }

    /// <summary>Gets or sets the corner radius of the ring.</summary>
    public CornerRadius Radius
    {
        get => GetValue(RadiusProperty);
        set => SetValue(RadiusProperty, value);
    }

    /// <inheritdoc />
    public override void Render(DrawingContext context)
    {
        base.Render(context);

        if (Stroke is null || Thickness <= 0)
            return;

        var inset = Offset + (Thickness / 2);
        var available = Bounds.Size - new Size(inset * 2, inset * 2);
        if (available.Width <= 0 || available.Height <= 0)
            return;

        var rect = new Rect(inset, inset, available.Width, available.Height);
        var radius = Math.Max(0, Radius.TopLeft + Offset);

        context.DrawRectangle(null, new Pen(Stroke, Thickness), rect, radius, radius);
    }
}
