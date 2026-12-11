using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
using MavUI.Controls;
using MavUI.Theming;
using Button = MavUI.Controls.Button;
using Xunit;

namespace MavUI.Tests;

public class CoreControlsTests
{
    [AvaloniaFact]
    public void Icon_button_toggles_checked_state()
    {
        var button = new IconButton { IsToggle = true, Icon = Icons.Favorite.ToGlyph() };
        var window = Show(button);

        try
        {
            var center = Center(button, window);
            window.MouseDown(center, MouseButton.Left);
            window.MouseUp(center, MouseButton.Left);
            Dispatcher.UIThread.RunJobs();

            Assert.True(button.IsChecked);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Card_executes_command_when_interactive()
    {
        var executed = 0;
        var command = new DelegateCommand(() => executed++);
        var card = new Card { IsInteractive = true, Command = command, Content = "card" };
        var window = Show(card);

        try
        {
            var center = Center(card, window);
            window.MouseDown(center, MouseButton.Left);
            window.MouseUp(center, MouseButton.Left);
            Dispatcher.UIThread.RunJobs();

            Assert.Equal(1, executed);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Static_card_is_not_focusable()
    {
        var card = new Card { Content = "card" };
        Assert.False(card.Focusable);

        card.IsInteractive = true;
        Assert.True(card.Focusable);
    }

    [AvaloniaFact]
    public void Pressing_a_button_starts_a_ripple()
    {
        var button = new Button { Content = "tap" };
        var window = Show(button);

        try
        {
            var ripple = button.GetVisualDescendants().OfType<Ripple>().Single();
            Assert.Equal(0, ripple.ActiveDropCount);

            var center = Center(button, window);
            window.MouseDown(center, MouseButton.Left);
            Dispatcher.UIThread.RunJobs();

            Assert.Equal(1, ripple.ActiveDropCount);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Surface_tone_selects_pseudo_class()
    {
        var surface = new Surface { Tone = SurfaceTone.ContainerHigh };
        var window = Show(surface);

        try
        {
            Dispatcher.UIThread.RunJobs();
            var brush = Assert.IsType<Avalonia.Media.SolidColorBrush>(surface.Background);
            Assert.Equal(Avalonia.Media.Color.Parse("#ECE6F0"), brush.Color);
        }
        finally
        {
            window.Close();
        }
    }

    private static Window Show(Control control)
    {
        var window = new Window { Width = 480, Height = 320, Content = control };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        return window;
    }

    private static Point Center(Control control, Window window) =>
        control.TranslatePoint(new Point(control.Bounds.Width / 2, control.Bounds.Height / 2), window)
        ?? new Point(10, 10);

    private sealed class DelegateCommand(Action execute) : System.Windows.Input.ICommand
    {
        public event EventHandler? CanExecuteChanged
        {
            add { }
            remove { }
        }

        public bool CanExecute(object? parameter) => true;

        public void Execute(object? parameter) => execute();
    }
}
