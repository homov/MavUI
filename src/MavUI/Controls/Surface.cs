using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;

namespace MavUI.Controls;

/// <summary>Surface colour roles a <see cref="Surface"/> can take.</summary>
public enum SurfaceTone
{
    /// <summary>Default surface.</summary>
    Surface,

    /// <summary>Dimmed surface, used behind modals.</summary>
    Dim,

    /// <summary>Bright surface.</summary>
    Bright,

    /// <summary>Lowest container level.</summary>
    ContainerLowest,

    /// <summary>Low container level.</summary>
    ContainerLow,

    /// <summary>Default container level.</summary>
    Container,

    /// <summary>High container level.</summary>
    ContainerHigh,

    /// <summary>Highest container level.</summary>
    ContainerHighest,

    /// <summary>Primary role, for emphasis.</summary>
    Primary,

    /// <summary>Secondary role.</summary>
    Secondary,

    /// <summary>Tertiary role.</summary>
    Tertiary,

    /// <summary>Error role.</summary>
    Error,
}

/// <summary>
/// A Material Design surface: a container with a colour role, an elevation level and a corner
/// radius. It is the base every composite component is built on.
/// </summary>
[PseudoClasses(":tone-surface", ":tone-dim", ":tone-bright", ":tone-container-lowest", ":tone-container-low",
    ":tone-container", ":tone-container-high", ":tone-container-highest", ":tone-primary", ":tone-secondary",
    ":tone-tertiary", ":tone-error", ":interactive")]
public class Surface : ContentControl
{
    /// <summary>Defines the <see cref="Tone"/> property.</summary>
    public static readonly StyledProperty<SurfaceTone> ToneProperty =
        AvaloniaProperty.Register<Surface, SurfaceTone>(nameof(Tone));

    /// <summary>Defines the <see cref="Elevation"/> property.</summary>
    public static readonly StyledProperty<int> ElevationProperty =
        AvaloniaProperty.Register<Surface, int>(nameof(Elevation));

    /// <summary>Defines the <see cref="Shape"/> property.</summary>
    public static readonly StyledProperty<CornerRadius> ShapeProperty =
        AvaloniaProperty.Register<Surface, CornerRadius>(nameof(Shape));

    /// <summary>Defines the <see cref="ContentPadding"/> property.</summary>
    public static readonly StyledProperty<Thickness> ContentPaddingProperty =
        AvaloniaProperty.Register<Surface, Thickness>(nameof(ContentPadding));

    /// <summary>Defines the <see cref="IsInteractive"/> property.</summary>
    public static readonly StyledProperty<bool> IsInteractiveProperty =
        AvaloniaProperty.Register<Surface, bool>(nameof(IsInteractive));

    static Surface()
    {
        ToneProperty.Changed.AddClassHandler<Surface>(static (surface, _) => surface.UpdatePseudoClasses());
        ElevationProperty.Changed.AddClassHandler<Surface>(static (surface, _) => surface.UpdateElevation());
        IsInteractiveProperty.Changed.AddClassHandler<Surface>(static (surface, _) => surface.OnInteractiveChanged());
    }

    /// <summary>Gets or sets the colour role.</summary>
    public SurfaceTone Tone
    {
        get => GetValue(ToneProperty);
        set => SetValue(ToneProperty, value);
    }

    /// <summary>Gets or sets the elevation level, from 0 to 5.</summary>
    public int Elevation
    {
        get => GetValue(ElevationProperty);
        set => SetValue(ElevationProperty, value);
    }

    /// <summary>Gets or sets the corner radius.</summary>
    public CornerRadius Shape
    {
        get => GetValue(ShapeProperty);
        set => SetValue(ShapeProperty, value);
    }

    /// <summary>Gets or sets the padding between the border and the content.</summary>
    public Thickness ContentPadding
    {
        get => GetValue(ContentPaddingProperty);
        set => SetValue(ContentPaddingProperty, value);
    }

    /// <summary>Gets or sets whether the surface reacts to pointer and focus input with a state layer.</summary>
    public bool IsInteractive
    {
        get => GetValue(IsInteractiveProperty);
        set => SetValue(IsInteractiveProperty, value);
    }

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(Surface);

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        UpdatePseudoClasses();
        UpdateElevation();
    }

    private void UpdatePseudoClasses()
    {
        var tone = Tone;
        PseudoClasses.Set(":tone-surface", tone == SurfaceTone.Surface);
        PseudoClasses.Set(":tone-dim", tone == SurfaceTone.Dim);
        PseudoClasses.Set(":tone-bright", tone == SurfaceTone.Bright);
        PseudoClasses.Set(":tone-container-lowest", tone == SurfaceTone.ContainerLowest);
        PseudoClasses.Set(":tone-container-low", tone == SurfaceTone.ContainerLow);
        PseudoClasses.Set(":tone-container", tone == SurfaceTone.Container);
        PseudoClasses.Set(":tone-container-high", tone == SurfaceTone.ContainerHigh);
        PseudoClasses.Set(":tone-container-highest", tone == SurfaceTone.ContainerHighest);
        PseudoClasses.Set(":tone-primary", tone == SurfaceTone.Primary);
        PseudoClasses.Set(":tone-secondary", tone == SurfaceTone.Secondary);
        PseudoClasses.Set(":tone-tertiary", tone == SurfaceTone.Tertiary);
        PseudoClasses.Set(":tone-error", tone == SurfaceTone.Error);
    }

    private void UpdateElevation()
    {
        var level = Math.Clamp(Elevation, 0, 5);
        for (var i = 0; i <= 5; i++)
            PseudoClasses.Set($":elevation{i}", i == level);
    }

    private void OnInteractiveChanged()
    {
        Focusable = IsInteractive;
        IsTabStop = IsInteractive;
        PseudoClasses.Set(":interactive", IsInteractive);
    }
}
