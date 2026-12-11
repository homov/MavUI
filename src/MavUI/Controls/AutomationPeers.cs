using System.Globalization;
using Avalonia.Automation;
using Avalonia.Automation.Peers;
using Avalonia.Automation.Provider;

namespace MavUI.Controls;

/// <summary>Automation peer for <see cref="Icon"/>: exposes the icon as an image.</summary>
public class IconAutomationPeer(Icon owner) : ControlAutomationPeer(owner)
{
    /// <inheritdoc />
    protected override AutomationControlType GetAutomationControlTypeCore() => AutomationControlType.Image;

    /// <inheritdoc />
    protected override string GetClassNameCore() => nameof(Icon);
}

/// <summary>
/// Automation peer for <see cref="Card"/>. An interactive card behaves as a button and implements
/// the invoke pattern; a static card is a group that is not focusable.
/// </summary>
public class CardAutomationPeer(Card owner) : ControlAutomationPeer(owner), IInvokeProvider
{
    private Card Card => (Card)Owner;

    /// <inheritdoc />
    protected override AutomationControlType GetAutomationControlTypeCore() =>
        Card.IsInteractive ? AutomationControlType.Button : AutomationControlType.Pane;

    /// <inheritdoc />
    protected override string GetClassNameCore() => nameof(Card);

    /// <inheritdoc />
    protected override bool IsControlElementCore() => true;

    /// <inheritdoc />
    protected override bool IsContentElementCore() => Card.IsInteractive;

    /// <inheritdoc />
    public void Invoke() => Card.ActivateFromAutomation();

    /// <inheritdoc />
    protected override string? GetNameCore()
    {
        var name = base.GetNameCore();
        return string.IsNullOrEmpty(name) ? AutomationProperties.GetName(Card) : name;
    }
}

/// <summary>Automation peer for <see cref="TextField"/>.</summary>
public class TextFieldAutomationPeer(TextField owner) : ControlAutomationPeer(owner)
{
    /// <inheritdoc />
    protected override AutomationControlType GetAutomationControlTypeCore() => AutomationControlType.Group;

    /// <inheritdoc />
    protected override string GetClassNameCore() => nameof(TextField);

    /// <inheritdoc />
    protected override string? GetNameCore()
    {
        var name = base.GetNameCore();
        return string.IsNullOrEmpty(name) ? ((TextField)Owner).Label : name;
    }
}

/// <summary>Automation peer for <see cref="Divider"/>.</summary>
public class DividerAutomationPeer(Divider owner) : ControlAutomationPeer(owner)
{
    /// <inheritdoc />
    protected override AutomationControlType GetAutomationControlTypeCore() => AutomationControlType.Separator;

    /// <inheritdoc />
    protected override string GetClassNameCore() => nameof(Divider);

    /// <inheritdoc />
    protected override bool IsContentElementCore() => false;
}

/// <summary>Automation peer for <see cref="Badge"/>.</summary>
public class BadgeAutomationPeer(Badge owner) : ControlAutomationPeer(owner)
{
    /// <inheritdoc />
    protected override AutomationControlType GetAutomationControlTypeCore() => AutomationControlType.Text;

    /// <inheritdoc />
    protected override string GetClassNameCore() => nameof(Badge);

    /// <inheritdoc />
    protected override string? GetNameCore()
    {
        var name = base.GetNameCore();
        if (!string.IsNullOrEmpty(name))
            return name;

        var badge = (Badge)Owner;
        if (badge.Variant == BadgeVariant.Dot)
            return "Badge";

        return badge.Value > badge.MaxValue
            ? string.Create(CultureInfo.CurrentCulture, $"{badge.MaxValue}+")
            : badge.Value.ToString(CultureInfo.CurrentCulture);
    }
}

/// <summary>Automation peer for <see cref="ProgressIndicator"/>.</summary>
public class ProgressIndicatorAutomationPeer(ProgressIndicator owner) : ControlAutomationPeer(owner), IRangeValueProvider
{
    private ProgressIndicator Indicator => (ProgressIndicator)Owner;

    /// <inheritdoc />
    protected override AutomationControlType GetAutomationControlTypeCore() => AutomationControlType.ProgressBar;

    /// <inheritdoc />
    protected override string GetClassNameCore() => nameof(ProgressIndicator);

    /// <inheritdoc />
    public bool IsReadOnly => true;

    /// <inheritdoc />
    public double Minimum => Indicator.Minimum;

    /// <inheritdoc />
    public double Maximum => Indicator.Maximum;

    /// <inheritdoc />
    public double Value => Indicator.Value;

    /// <inheritdoc />
    public double SmallChange => Indicator.SmallChange;

    /// <inheritdoc />
    public double LargeChange => Indicator.LargeChange;

    /// <inheritdoc />
    public void SetValue(double value)
    {
    }
}

/// <summary>Automation peer for <see cref="Slider"/>.</summary>
public class SliderAutomationPeer(Slider owner) : ControlAutomationPeer(owner), IRangeValueProvider
{
    private Slider Slider => (Slider)Owner;

    /// <inheritdoc />
    protected override AutomationControlType GetAutomationControlTypeCore() => AutomationControlType.Slider;

    /// <inheritdoc />
    protected override string GetClassNameCore() => nameof(Slider);

    /// <inheritdoc />
    public bool IsReadOnly => !Slider.IsEffectivelyEnabled;

    /// <inheritdoc />
    public double Minimum => Slider.Minimum;

    /// <inheritdoc />
    public double Maximum => Slider.Maximum;

    /// <inheritdoc />
    public double Value => Slider.Value;

    /// <inheritdoc />
    public double SmallChange => Slider.SmallChange;

    /// <inheritdoc />
    public double LargeChange => Slider.LargeChange;

    /// <inheritdoc />
    public void SetValue(double value) => Slider.SetCurrentValue(Slider.ValueProperty, value);
}
