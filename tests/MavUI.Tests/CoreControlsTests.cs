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
    public void Touch_tap_activates_button()
    {
        var clicks = 0;
        var button = new Button { Content = "tap" };
        button.Click += (_, _) => clicks++;
        var window = Show(button);

        try
        {
            var center = Center(button, window);
            using (var touch = window.TouchBegin(center))
            {
                Dispatcher.UIThread.RunJobs();
                Assert.Equal(1, button.GetVisualDescendants().OfType<Ripple>().Single().ActiveDropCount);

                window.TouchEnd(touch, center);
            }

            Dispatcher.UIThread.RunJobs();
            Assert.Equal(1, clicks);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Button_leading_icon_is_part_of_the_template()
    {
        var button = new Button { Content = "Save", LeadingIcon = Icons.Save.ToGlyph() };
        var window = Show(button);

        try
        {
            Dispatcher.UIThread.RunJobs();

            var leading = button.GetVisualDescendants().OfType<Icon>().Single(icon => icon.Name == "PART_LeadingIcon");
            Assert.True(leading.IsVisible);
            Assert.Equal(Icons.Save.ToGlyph(), leading.Glyph);

            button.LeadingIcon = null;
            Dispatcher.UIThread.RunJobs();
            Assert.False(leading.IsVisible);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Icon_button_tooltip_sets_attached_tip()
    {
        var button = new IconButton { Icon = Icons.Delete.ToGlyph(), Tooltip = "Delete" };
        Assert.Equal("Delete", ToolTip.GetTip(button));

        button.Tooltip = "Remove";
        Assert.Equal("Remove", ToolTip.GetTip(button));
    }

    [AvaloniaFact]
    public void Surface_becomes_focusable_when_interactive()
    {
        var surface = new Surface { Content = "row" };
        Assert.False(surface.Focusable);

        surface.IsInteractive = true;
        Assert.True(surface.Focusable);
        Assert.True(surface.IsTabStop);

        surface.IsInteractive = false;
        Assert.False(surface.Focusable);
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

            Assert.True(
                ripple.ActiveDropCount == 1,
                $"drops={ripple.ActiveDropCount}, host={ripple.DebugHost}, bounds={ripple.Bounds}");
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void State_layer_tints_on_hover()
    {
        var button = new Button { Content = "hover" };
        var window = Show(button);

        try
        {
            var layer = button.GetVisualDescendants().OfType<StateLayer>().Single();
            Assert.Equal(0, layer.CurrentOpacity);

            var center = Center(button, window);
            window.MouseMove(center);
            Dispatcher.UIThread.RunJobs();

            Assert.Equal(0.08, layer.CurrentOpacity, 3);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Typography_applies_scale_role()
    {
        var title = new TextBlock { Text = "Title" };
        Typography.SetStyle(title, TypeStyle.HeadlineSmall);
        var window = Show(title);

        try
        {
            Dispatcher.UIThread.RunJobs();
            Assert.Equal(24, title.FontSize, 3);
            Assert.Equal(32, title.LineHeight, 3);
            Assert.Equal(Avalonia.Media.FontWeight.Normal, title.FontWeight);

            Typography.SetStyle(title, TypeStyle.LabelLarge);
            Assert.Equal(14, title.FontSize, 3);
            Assert.Equal(Avalonia.Media.FontWeight.Medium, title.FontWeight);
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
