using System.Windows.Input;
using Avalonia;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;

namespace MavUI.Controls;

/// <summary>
/// Material Design 3 split button: a primary action paired with a secondary menu trigger.
/// </summary>
[PseudoClasses(":filled", ":tonal", ":outlined", ":elevated")]
public class SplitButton : TemplatedControl
{
    /// <summary>Defines the <see cref="Variant"/> property.</summary>
    public static readonly StyledProperty<ButtonVariant> VariantProperty =
        AvaloniaProperty.Register<SplitButton, ButtonVariant>(nameof(Variant));

    /// <summary>Defines the <see cref="Content"/> property.</summary>
    public static readonly StyledProperty<object?> ContentProperty =
        AvaloniaProperty.Register<SplitButton, object?>(nameof(Content));

    /// <summary>Defines the <see cref="Menu"/> property.</summary>
    public static readonly StyledProperty<FlyoutBase?> MenuProperty =
        AvaloniaProperty.Register<SplitButton, FlyoutBase?>(nameof(Menu));

    /// <summary>Defines the <see cref="Command"/> property.</summary>
    public static readonly StyledProperty<ICommand?> CommandProperty =
        Avalonia.Controls.Button.CommandProperty.AddOwner<SplitButton>();

    /// <summary>Defines the <see cref="CommandParameter"/> property.</summary>
    public static readonly StyledProperty<object?> CommandParameterProperty =
        Avalonia.Controls.Button.CommandParameterProperty.AddOwner<SplitButton>();

    /// <summary>Defines the <see cref="MenuCommand"/> property.</summary>
    public static readonly StyledProperty<ICommand?> MenuCommandProperty =
        AvaloniaProperty.Register<SplitButton, ICommand?>(nameof(MenuCommand));

    private Control? _primary;
    private Control? _secondary;

    static SplitButton()
    {
        VariantProperty.Changed.AddClassHandler<SplitButton>(static (button, _) => button.UpdatePseudoClasses());
    }

    /// <summary>Gets or sets the visual variant.</summary>
    public ButtonVariant Variant
    {
        get => GetValue(VariantProperty);
        set => SetValue(VariantProperty, value);
    }

    /// <summary>Gets or sets the primary action content.</summary>
    public object? Content
    {
        get => GetValue(ContentProperty);
        set => SetValue(ContentProperty, value);
    }

    /// <summary>Gets or sets the flyout/menu shown by the secondary action.</summary>
    public FlyoutBase? Menu
    {
        get => GetValue(MenuProperty);
        set => SetValue(MenuProperty, value);
    }

    /// <summary>Gets or sets the primary action command.</summary>
    public ICommand? Command
    {
        get => GetValue(CommandProperty);
        set => SetValue(CommandProperty, value);
    }

    /// <summary>Gets or sets the primary action command parameter.</summary>
    public object? CommandParameter
    {
        get => GetValue(CommandParameterProperty);
        set => SetValue(CommandParameterProperty, value);
    }

    /// <summary>Gets or sets the command executed when the secondary action is pressed.</summary>
    public ICommand? MenuCommand
    {
        get => GetValue(MenuCommandProperty);
        set => SetValue(MenuCommandProperty, value);
    }

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(SplitButton);

    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer() => new SplitButtonAutomationPeer(this);

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);

        if (_primary is not null)
            _primary.PointerReleased -= OnPrimaryReleased;
        if (_secondary is not null)
            _secondary.PointerReleased -= OnSecondaryReleased;

        _primary = e.NameScope.Find<Control>("PART_Primary");
        _secondary = e.NameScope.Find<Control>("PART_Secondary");

        if (_primary is not null)
            _primary.PointerReleased += OnPrimaryReleased;
        if (_secondary is not null)
            _secondary.PointerReleased += OnSecondaryReleased;

        UpdatePseudoClasses();
    }

    /// <summary>Invokes the primary action.</summary>
    public void InvokePrimary()
    {
        if (!IsEffectivelyEnabled)
            return;

        var command = Command;
        var parameter = CommandParameter;
        if (command is null || command.CanExecute(parameter))
            command?.Execute(parameter);
    }

    /// <summary>Invokes the secondary action and opens the menu if present.</summary>
    public void InvokeSecondary()
    {
        if (!IsEffectivelyEnabled)
            return;

        var command = MenuCommand;
        var parameter = CommandParameter;
        if (command?.CanExecute(parameter) == true)
            command.Execute(parameter);

        if (Menu is { } menu && _secondary is not null)
            menu.ShowAt(_secondary);
    }

    private void OnPrimaryReleased(object? sender, PointerReleasedEventArgs e)
    {
        if (e.InitialPressMouseButton != MouseButton.Left)
            return;

        InvokePrimary();
        e.Handled = true;
    }

    private void OnSecondaryReleased(object? sender, PointerReleasedEventArgs e)
    {
        if (e.InitialPressMouseButton != MouseButton.Left)
            return;

        InvokeSecondary();
        e.Handled = true;
    }

    private void UpdatePseudoClasses()
    {
        var variant = Variant;
        PseudoClasses.Set(":filled", variant == ButtonVariant.Filled);
        PseudoClasses.Set(":tonal", variant == ButtonVariant.Tonal);
        PseudoClasses.Set(":outlined", variant == ButtonVariant.Outlined);
        PseudoClasses.Set(":elevated", variant == ButtonVariant.Elevated);
    }
}
