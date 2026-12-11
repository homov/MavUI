using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
using MavUI.Controls;
using Xunit;
using RadioButton = MavUI.Controls.RadioButton;
using Slider = MavUI.Controls.Slider;

namespace MavUI.Tests;

public class FormControlsTests
{
    [AvaloniaFact]
    public void TextField_default_variant_is_filled()
    {
        var field = new TextField();
        Assert.Equal(TextFieldVariant.Filled, field.Variant);
    }

    [AvaloniaFact]
    public void TextField_syncs_text_with_inner_text_box()
    {
        var field = new TextField { Label = "Name" };
        var window = Show(field);

        try
        {
            Dispatcher.UIThread.RunJobs();
            var inner = field.GetVisualDescendants().OfType<TextBox>().Single(tb => tb.Name == "PART_TextBox");

            field.Text = "hello";
            Dispatcher.UIThread.RunJobs();
            Assert.Equal("hello", inner.Text);

            inner.Text = "world";
            Dispatcher.UIThread.RunJobs();
            Assert.Equal("world", field.Text);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void TextField_clear_button_clears_text()
    {
        var field = new TextField { IsClearable = true, Text = "hello" };
        var window = Show(field);

        try
        {
            Dispatcher.UIThread.RunJobs();
            var clear = field.GetVisualDescendants().OfType<Avalonia.Controls.Button>().Single(b => b.Name == "PART_Clear");
            Assert.True(clear.IsVisible);

            Click(window, clear);
            Dispatcher.UIThread.RunJobs();

            Assert.Null(field.Text);
            Assert.False(clear.IsVisible);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void TextField_error_state_shows_error_text()
    {
        var field = new TextField
        {
            Label = "Email",
            Text = "bad",
            IsError = true,
            ErrorText = "Invalid email",
            SupportingText = "Helper",
        };
        var window = Show(field);

        try
        {
            Dispatcher.UIThread.RunJobs();
            var error = field.GetVisualDescendants().OfType<TextBlock>().Single(t => t.Name == "PART_Error");
            var supporting = field.GetVisualDescendants().OfType<TextBlock>().Single(t => t.Name == "PART_Supporting");

            Assert.True(error.IsVisible);
            Assert.Equal("Invalid email", error.Text);
            Assert.False(supporting.IsVisible);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Checkbox_toggles_when_clicked()
    {
        var box = new Checkbox { Label = "Accept" };
        var window = Show(box);

        try
        {
            Assert.False(box.IsChecked);
            Click(window, box);
            Assert.True(box.IsChecked);
            Click(window, box);
            Assert.False(box.IsChecked);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Checkbox_supports_indeterminate_state()
    {
        var box = new Checkbox { IsThreeState = true, IsChecked = null };
        var window = Show(box);

        try
        {
            Dispatcher.UIThread.RunJobs();
            var mark = box.GetVisualDescendants().OfType<Icon>().Single(i => i.Name == "PART_Indeterminate");
            Assert.True(mark.IsVisible);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Radio_button_group_selects_one()
    {
        var a = new RadioButton { Label = "A", GroupName = "g" };
        var b = new RadioButton { Label = "B", GroupName = "g" };
        var panel = new StackPanel { Children = { a, b } };
        var window = Show(panel);

        try
        {
            Click(window, a);
            Assert.True(a.IsChecked);
            Assert.False(b.IsChecked);

            Click(window, b);
            Assert.False(a.IsChecked);
            Assert.True(b.IsChecked);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Switch_toggles_when_clicked()
    {
        var toggle = new Switch { Label = "Wi-Fi" };
        var window = Show(toggle);

        try
        {
            Assert.False(toggle.IsChecked);
            Click(window, toggle);
            Assert.True(toggle.IsChecked);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Slider_updates_value_and_visual_range()
    {
        var slider = new Slider { Minimum = 0, Maximum = 100, Value = 25, Width = 200 };
        var window = Show(slider);

        try
        {
            Dispatcher.UIThread.RunJobs();
            Assert.Equal(25, slider.Value);

            slider.Value = 50;
            Dispatcher.UIThread.RunJobs();
            Assert.Equal(50, slider.Value);

            slider.Minimum = 0;
            slider.Maximum = 10;
            slider.Value = 10;
            Dispatcher.UIThread.RunJobs();
            Assert.Equal(10, slider.Value);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Divider_vertical_uses_vertical_layout()
    {
        var divider = new Divider { Orientation = Avalonia.Layout.Orientation.Vertical };
        var window = new Window
        {
            Width = 200,
            Height = 200,
            Content = new StackPanel
            {
                Orientation = Avalonia.Layout.Orientation.Horizontal,
                Height = 100,
                Children = { divider },
            },
        };
        window.Show();
        Dispatcher.UIThread.RunJobs();

        try
        {
            Assert.True(divider.Bounds.Width > 0);
            Assert.True(divider.Bounds.Width <= 2);
            Assert.True(divider.Bounds.Height > 10);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Badge_formats_value_and_max()
    {
        var badge = new Badge { Value = 1200, MaxValue = 999 };
        var window = Show(badge);

        try
        {
            Dispatcher.UIThread.RunJobs();
            var text = badge.GetVisualDescendants().OfType<TextBlock>().Single(t => t.Name == "PART_Text");
            Assert.Equal("999+", text.Text);

            badge.Value = 7;
            Dispatcher.UIThread.RunJobs();
            Assert.Equal("7", text.Text);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Badge_dot_hides_text()
    {
        var badge = new Badge { Variant = BadgeVariant.Dot, Value = 5 };
        var window = Show(badge);

        try
        {
            Dispatcher.UIThread.RunJobs();
            var text = badge.GetVisualDescendants().OfType<TextBlock>().Single(t => t.Name == "PART_Text");
            Assert.False(text.IsVisible);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Progress_indicator_reports_determinate_fraction_layout()
    {
        var indicator = new ProgressIndicator
        {
            Minimum = 0,
            Maximum = 100,
            Value = 25,
            Width = 200,
        };
        var window = Show(indicator);

        try
        {
            Dispatcher.UIThread.RunJobs();
            var columns = indicator.GetVisualDescendants().OfType<Grid>().Single(g => g.Name == "PART_LinearColumns");
            Assert.True(columns.ColumnDefinitions[0].Width.Value > 0);
            Assert.True(columns.ColumnDefinitions[1].Width.Value > 0);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Progress_indicator_switches_shape_visibility()
    {
        var indicator = new ProgressIndicator { Shape = ProgressIndicatorShape.Circular, IsIndeterminate = true };
        var window = Show(indicator);

        try
        {
            Dispatcher.UIThread.RunJobs();
            var linear = indicator.GetVisualDescendants().OfType<Grid>().Single(g => g.Name == "PART_Linear");
            var circular = indicator.GetVisualDescendants().OfType<Panel>().Single(p => p.Name == "PART_Circular");

            Assert.False(linear.IsVisible);
            Assert.True(circular.IsVisible);

            indicator.Shape = ProgressIndicatorShape.Linear;
            Dispatcher.UIThread.RunJobs();
            Assert.True(linear.IsVisible);
            Assert.False(circular.IsVisible);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Checkbox_hides_supporting_text_when_empty()
    {
        var box = new Checkbox { Label = "Accept" };
        var window = Show(box);

        try
        {
            Dispatcher.UIThread.RunJobs();
            var supporting = box.GetVisualDescendants().OfType<TextBlock>().Single(t => t.Name == "PART_Supporting");
            Assert.False(supporting.IsVisible);

            box.SupportingText = "Required";
            Dispatcher.UIThread.RunJobs();
            Assert.True(supporting.IsVisible);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Switch_hides_supporting_text_when_empty()
    {
        var toggle = new Switch { Label = "Wi-Fi" };
        var window = Show(toggle);

        try
        {
            Dispatcher.UIThread.RunJobs();
            var supporting = toggle.GetVisualDescendants().OfType<TextBlock>().Single(t => t.Name == "PART_Supporting");
            Assert.False(supporting.IsVisible);

            toggle.SupportingText = "Use nearby networks";
            Dispatcher.UIThread.RunJobs();
            Assert.True(supporting.IsVisible);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void TextField_hides_messages_when_empty()
    {
        var field = new TextField { Label = "Name" };
        var window = Show(field);

        try
        {
            Dispatcher.UIThread.RunJobs();
            var messages = field.GetVisualDescendants().OfType<Panel>().Single(p => p.Name == "PART_Messages");
            var supporting = field.GetVisualDescendants().OfType<TextBlock>().Single(t => t.Name == "PART_Supporting");
            var error = field.GetVisualDescendants().OfType<TextBlock>().Single(t => t.Name == "PART_Error");

            Assert.False(messages.IsVisible);
            Assert.False(supporting.IsVisible);
            Assert.False(error.IsVisible);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void TextField_floats_label_when_focused()
    {
        var field = new TextField { Label = "Name" };
        var window = Show(field);

        try
        {
            Dispatcher.UIThread.RunJobs();
            var label = field.GetVisualDescendants().OfType<TextBlock>().Single(t => t.Name == "PART_Label");
            var inner = field.GetVisualDescendants().OfType<TextBox>().Single(tb => tb.Name == "PART_TextBox");

            Assert.Equal(1, Grid.GetRow(label));

            inner.Focus();
            Dispatcher.UIThread.RunJobs();

            Assert.Equal(0, Grid.GetRow(label));
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Switch_toggles_on_touch_tap()
    {
        var toggle = new Switch { Label = "Wi-Fi" };
        var window = Show(toggle);

        try
        {
            var center = Center(toggle, window);
            using (var touch = window.TouchBegin(center))
            {
                window.TouchEnd(touch, center);
            }

            Dispatcher.UIThread.RunJobs();
            Assert.True(toggle.IsChecked);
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

    private static void Click(Window window, Control target)
    {
        var point = Center(target, window);
        window.MouseDown(point, MouseButton.Left);
        window.MouseUp(point, MouseButton.Left);
        Dispatcher.UIThread.RunJobs();
    }

    private static Point Center(Control control, Window window) =>
        control.TranslatePoint(new Point(control.Bounds.Width / 2, control.Bounds.Height / 2), window)
        ?? new Point(10, 10);
}
