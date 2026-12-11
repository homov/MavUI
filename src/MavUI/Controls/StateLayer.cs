using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;

namespace MavUI.Controls;

/// <summary>
/// Material Design state layer: the tinted overlay that shows hover, focus and press.
/// It follows its templated ancestor and keeps the strongest active state, so a control
/// theme only has to place the layer instead of styling four pseudo-classes.
/// </summary>
public class StateLayer : Border
{
    private InputElement? _host;
    private bool _hovered;
    private bool _pressed;
    private bool _focused;

    internal double CurrentOpacity { get; private set; }

    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);

        IsHitTestVisible = false;
        _host = FindHost();
        if (_host is null)
            return;

        _host.AddHandler(InputElement.PointerEnteredEvent, OnPointerEntered, RoutingStrategies.Direct | RoutingStrategies.Bubble);
        _host.AddHandler(InputElement.PointerExitedEvent, OnPointerExited, RoutingStrategies.Direct | RoutingStrategies.Bubble);
        _host.AddHandler(InputElement.PointerPressedEvent, OnPointerPressed, RoutingStrategies.Bubble, handledEventsToo: true);
        _host.AddHandler(InputElement.PointerReleasedEvent, OnPointerReleased, RoutingStrategies.Bubble, handledEventsToo: true);
        _host.AddHandler(InputElement.PointerCaptureLostEvent, OnPointerCaptureLost, RoutingStrategies.Bubble, handledEventsToo: true);
        _host.AddHandler(InputElement.GotFocusEvent, OnGotFocus, RoutingStrategies.Direct | RoutingStrategies.Bubble);
        _host.AddHandler(InputElement.LostFocusEvent, OnLostFocus, RoutingStrategies.Direct | RoutingStrategies.Bubble);
        _host.PropertyChanged += OnHostPropertyChanged;

        Update();
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        if (_host is not null)
        {
            _host.RemoveHandler(InputElement.PointerEnteredEvent, OnPointerEntered);
            _host.RemoveHandler(InputElement.PointerExitedEvent, OnPointerExited);
            _host.RemoveHandler(InputElement.PointerPressedEvent, OnPointerPressed);
            _host.RemoveHandler(InputElement.PointerReleasedEvent, OnPointerReleased);
            _host.RemoveHandler(InputElement.PointerCaptureLostEvent, OnPointerCaptureLost);
            _host.RemoveHandler(InputElement.GotFocusEvent, OnGotFocus);
            _host.RemoveHandler(InputElement.LostFocusEvent, OnLostFocus);
            _host.PropertyChanged -= OnHostPropertyChanged;
            _host = null;
        }

        _hovered = _pressed = _focused = false;
        base.OnDetachedFromVisualTree(e);
    }

    private void OnHostPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Property == InputElement.IsEnabledProperty)
            Update();
    }

    private void OnPointerEntered(object? sender, PointerEventArgs e)
    {
        _hovered = true;
        Update();
    }

    private void OnPointerExited(object? sender, PointerEventArgs e)
    {
        _hovered = false;
        Update();
    }

    private void OnPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        _pressed = true;
        Update();
    }

    private void OnPointerReleased(object? sender, PointerReleasedEventArgs e)
    {
        _pressed = false;
        Update();
    }

    private void OnPointerCaptureLost(object? sender, PointerCaptureLostEventArgs e)
    {
        _pressed = false;
        Update();
    }

    private void OnGotFocus(object? sender, FocusChangedEventArgs e)
    {
        _focused = true;
        Update();
    }

    private void OnLostFocus(object? sender, RoutedEventArgs e)
    {
        _focused = false;
        Update();
    }

    private void Update()
    {
        CurrentOpacity = Compute();
        Opacity = CurrentOpacity;
    }

    private double Compute()
    {
        if (_host is not { IsEffectivelyEnabled: true })
            return 0;

        if (_pressed)
            return Lookup("Mav.State.Pressed");

        if (_focused)
            return Lookup("Mav.State.Focus");

        return _hovered ? Lookup("Mav.State.Hover") : 0;
    }

    private double Lookup(string key) =>
        ((IResourceHost)this).TryFindResource(key, out var value) && value is double opacity ? opacity : 0;

    private InputElement? FindHost()
    {
        InputElement? nearest = null;

        for (var parent = Parent; parent is not null; parent = parent.Parent)
        {
            if (parent is StyledElement { TemplatedParent: InputElement templated })
                return templated;

            nearest ??= parent as InputElement;
        }

        return nearest;
    }
}
