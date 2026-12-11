using Avalonia;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.Media;

namespace MavUI.Controls;

/// <summary>
/// Material Design 3 divider: a one-pixel rule with an optional inset from the container edge.
/// </summary>
[PseudoClasses(":horizontal", ":vertical")]
public class Divider : TemplatedControl
{
    /// <summary>Defines the <see cref="Orientation"/> property.</summary>
    public static readonly StyledProperty<Orientation> OrientationProperty =
        AvaloniaProperty.Register<Divider, Orientation>(nameof(Orientation));

    /// <summary>Defines the <see cref="Inset"/> property.</summary>
    public static readonly StyledProperty<Thickness> InsetProperty =
        AvaloniaProperty.Register<Divider, Thickness>(nameof(Inset));

    static Divider()
    {
        OrientationProperty.Changed.AddClassHandler<Divider>(static (divider, _) => divider.UpdateOrientation());
    }

    /// <summary>Gets or sets whether the rule is horizontal or vertical.</summary>
    public Orientation Orientation
    {
        get => GetValue(OrientationProperty);
        set => SetValue(OrientationProperty, value);
    }

    /// <summary>Gets or sets the inset applied to the rule.</summary>
    public Thickness Inset
    {
        get => GetValue(InsetProperty);
        set => SetValue(InsetProperty, value);
    }

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(Divider);

    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer() => new DividerAutomationPeer(this);

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        UpdateOrientation();
    }

    private void UpdateOrientation()
    {
        var vertical = Orientation == Orientation.Vertical;
        PseudoClasses.Set(":vertical", vertical);
        PseudoClasses.Set(":horizontal", !vertical);
    }
}
