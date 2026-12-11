using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;

namespace MavUI.Controls;

/// <summary>
/// Material Design 3 button. Derives from the Avalonia button, so <c>Command</c>,
/// <c>Click</c>, access keys and automation come for free.
/// </summary>
public class Button : Avalonia.Controls.Button
{
    /// <summary>Defines the <see cref="Variant"/> property.</summary>
    public static readonly StyledProperty<ButtonVariant> VariantProperty =
        AvaloniaProperty.Register<Button, ButtonVariant>(nameof(Variant));

    static Button()
    {
        VariantProperty.Changed.AddClassHandler<Button>(static (button, _) => button.UpdateVariantPseudoClasses());
    }

    /// <summary>Gets or sets the visual variant of the button.</summary>
    public ButtonVariant Variant
    {
        get => GetValue(VariantProperty);
        set => SetValue(VariantProperty, value);
    }

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(Button);

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        UpdateVariantPseudoClasses();
    }

    private void UpdateVariantPseudoClasses()
    {
        var variant = Variant;
        PseudoClasses.Set(":filled", variant == ButtonVariant.Filled);
        PseudoClasses.Set(":tonal", variant == ButtonVariant.Tonal);
        PseudoClasses.Set(":outlined", variant == ButtonVariant.Outlined);
        PseudoClasses.Set(":text", variant == ButtonVariant.Text);
        PseudoClasses.Set(":elevated", variant == ButtonVariant.Elevated);
    }
}
