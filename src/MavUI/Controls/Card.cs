using Avalonia;
using Avalonia.Controls;
using Avalonia.Automation.Peers;
using Avalonia.Controls.Metadata;
using Avalonia.Input;
using Avalonia.Interactivity;
using System.Windows.Input;

namespace MavUI.Controls;

/// <summary>Material Design 3 card variants.</summary>
public enum CardVariant
{
    /// <summary>Tonal container, no border.</summary>
    Filled,

    /// <summary>Tonal container with a shadow.</summary>
    Elevated,

    /// <summary>Transparent container with an outline.</summary>
    Outlined,
}

/// <summary>
/// Material Design 3 card. A card is a container; when <see cref="IsInteractive"/> is set it
/// becomes focusable, announces itself as a button and executes <see cref="Command"/> on click.
/// </summary>
[PseudoClasses(":filled", ":elevated", ":outlined", ":interactive")]
public class Card : ContentControl, ICommandSource
{
    /// <summary>Defines the <see cref="Variant"/> property.</summary>
    public static readonly StyledProperty<CardVariant> VariantProperty =
        AvaloniaProperty.Register<Card, CardVariant>(nameof(Variant));

    /// <summary>Defines the <see cref="IsInteractive"/> property.</summary>
    public static readonly StyledProperty<bool> IsInteractiveProperty =
        AvaloniaProperty.Register<Card, bool>(nameof(IsInteractive));

    /// <summary>Defines the <see cref="ContentPadding"/> property.</summary>
    public static readonly StyledProperty<Thickness> ContentPaddingProperty =
        AvaloniaProperty.Register<Card, Thickness>(nameof(ContentPadding), new Thickness(16));

    /// <summary>Defines the <see cref="Command"/> property.</summary>
    public static readonly StyledProperty<ICommand?> CommandProperty =
        Avalonia.Controls.Button.CommandProperty.AddOwner<Card>();

    /// <summary>Defines the <see cref="CommandParameter"/> property.</summary>
    public static readonly StyledProperty<object?> CommandParameterProperty =
        Avalonia.Controls.Button.CommandParameterProperty.AddOwner<Card>();

    static Card()
    {
        VariantProperty.Changed.AddClassHandler<Card>(static (card, _) => card.UpdatePseudoClasses());
        IsInteractiveProperty.Changed.AddClassHandler<Card>(static (card, _) => card.OnInteractiveChanged());
    }

    /// <summary>Raised when an interactive card is activated.</summary>
    public event EventHandler<RoutedEventArgs>? Click;

    /// <summary>Raised when the command's ability to execute changes.</summary>
    public event EventHandler? CanExecuteChanged;

    /// <inheritdoc />
    void ICommandSource.CanExecuteChanged(object? sender, EventArgs e) => CanExecuteChanged?.Invoke(this, e);

    /// <summary>Gets or sets the visual variant.</summary>
    public CardVariant Variant
    {
        get => GetValue(VariantProperty);
        set => SetValue(VariantProperty, value);
    }

    /// <summary>Gets or sets whether the card reacts to pointer input and can be activated.</summary>
    public bool IsInteractive
    {
        get => GetValue(IsInteractiveProperty);
        set => SetValue(IsInteractiveProperty, value);
    }

    /// <summary>Gets or sets the padding between the border and the content.</summary>
    public Thickness ContentPadding
    {
        get => GetValue(ContentPaddingProperty);
        set => SetValue(ContentPaddingProperty, value);
    }

    /// <summary>Gets or sets the command executed when the card is activated.</summary>
    public ICommand? Command
    {
        get => GetValue(CommandProperty);
        set => SetValue(CommandProperty, value);
    }

    /// <summary>Gets or sets the parameter passed to <see cref="Command"/>.</summary>
    public object? CommandParameter
    {
        get => GetValue(CommandParameterProperty);
        set => SetValue(CommandParameterProperty, value);
    }

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(Card);

    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer() => new CardAutomationPeer(this);

    /// <summary>Activates the card from the automation invoke pattern.</summary>
    internal void ActivateFromAutomation() => Activate();

    /// <inheritdoc />
    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        base.OnPointerReleased(e);

        if (IsInteractive && e.InitialPressMouseButton == MouseButton.Left)
            Activate();
    }

    /// <inheritdoc />
    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);

        if (IsInteractive && e.Key is Key.Enter or Key.Space)
        {
            Activate();
            e.Handled = true;
        }
    }

    private void Activate()
    {
        if (!IsEffectivelyEnabled)
            return;

        Click?.Invoke(this, new RoutedEventArgs());
        var command = Command;
        var parameter = CommandParameter;
        if (command?.CanExecute(parameter) == true)
            command.Execute(parameter);
    }

    private void OnInteractiveChanged()
    {
        Focusable = IsInteractive;
        IsTabStop = IsInteractive;
        UpdatePseudoClasses();
    }

    private void UpdatePseudoClasses()
    {
        var variant = Variant;
        PseudoClasses.Set(":filled", variant == CardVariant.Filled);
        PseudoClasses.Set(":elevated", variant == CardVariant.Elevated);
        PseudoClasses.Set(":outlined", variant == CardVariant.Outlined);
        PseudoClasses.Set(":interactive", IsInteractive);
    }
}
