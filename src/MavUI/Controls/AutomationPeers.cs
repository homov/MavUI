using Avalonia.Automation;
using Avalonia.Automation.Peers;
using Avalonia.Automation.Provider;
using Avalonia.Controls;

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
