using System.Linq;
using Avalonia;
using Avalonia.Automation.Peers;
using Avalonia.Automation.Provider;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using ToggleButton = Avalonia.Controls.Primitives.ToggleButton;
using MavUI.Controls;
using Xunit;
using SplitButton = MavUI.Controls.SplitButton;
using SplitButtonAutomationPeer = MavUI.Controls.SplitButtonAutomationPeer;

namespace MavUI.Tests;

public class M3ControlsTests
{
    [AvaloniaFact]
    public void Chip_defaults()
    {
        var chip = new Chip();
        Assert.Equal(ChipVariant.Assist, chip.Variant);
        Assert.False(chip.IsSelected);
        Assert.False(chip.IsElevated);
    }

    [AvaloniaFact]
    public void Input_chip_toggles_selection_on_click()
    {
        var chip = new Chip { Label = "Input", Variant = ChipVariant.Input };
        var window = Show(chip);

        try
        {
            Click(window, chip);
            Assert.True(chip.IsSelected);

            Click(window, chip);
            Assert.False(chip.IsSelected);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Chip_automation_peer_exposes_name_and_toggle()
    {
        var chip = new Chip { Label = "Filter", Variant = ChipVariant.Filter };
        var peer = new ChipAutomationPeer(chip);

        Assert.Equal("Filter", peer.GetName());
        Assert.Equal(AutomationControlType.Button, peer.GetAutomationControlType());

        peer.Toggle();
        Assert.True(chip.IsSelected);
        Assert.Equal(ToggleState.On, ((IToggleProvider)peer).ToggleState);
    }

    [AvaloniaFact]
    public void Chip_group_single_selection_tracks_selected_item()
    {
        var a = new Chip { Label = "Day", Variant = ChipVariant.Filter };
        var b = new Chip { Label = "Week", Variant = ChipVariant.Filter };
        var group = new ChipGroup { SelectionMode = ChipGroupSelectionMode.Single };
        group.Items.Add(a);
        group.Items.Add(b);

        var window = Show(group);

        try
        {
            Click(window, a);
            Assert.True(a.IsSelected);
            Assert.False(b.IsSelected);
            Assert.Same(a, group.SelectedItem);

            Click(window, b);
            Assert.False(a.IsSelected);
            Assert.True(b.IsSelected);
            Assert.Same(b, group.SelectedItem);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Segmented_button_single_selection_updates_index()
    {
        var segmented = new SegmentedButton { SelectedIndex = 0 };
        segmented.Items.Add(new SegmentedButtonItem { Content = "Day" });
        segmented.Items.Add(new SegmentedButtonItem { Content = "Week" });
        segmented.Items.Add(new SegmentedButtonItem { Content = "Month" });
        var window = Show(segmented);

        try
        {
            var containers = segmented.GetVisualDescendants().OfType<SegmentedButtonItem>().ToList();
            Assert.Equal(3, containers.Count);
            Assert.True(containers[0].IsSelected);

            Click(window, containers[1]);
            Assert.Equal(1, segmented.SelectedIndex);
            Assert.False(containers[0].IsSelected);
            Assert.True(containers[1].IsSelected);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Range_slider_clamps_values_to_bounds()
    {
        var slider = new RangeSlider
        {
            Minimum = 0,
            Maximum = 100,
            LowerValue = 20,
            UpperValue = 80,
        };

        slider.LowerValue = -10;
        Assert.Equal(0, slider.LowerValue);

        slider.UpperValue = 120;
        Assert.Equal(100, slider.UpperValue);
    }

    [AvaloniaFact]
    public void Range_slider_keeps_lower_below_upper()
    {
        var slider = new RangeSlider
        {
            Minimum = 0,
            Maximum = 100,
            LowerValue = 20,
            UpperValue = 80,
        };

        slider.LowerValue = 90;
        Assert.True(slider.LowerValue <= slider.UpperValue);

        slider.UpperValue = 10;
        Assert.True(slider.LowerValue <= slider.UpperValue);
    }

    [AvaloniaFact]
    public void Range_slider_automation_peer_has_name()
    {
        var slider = new RangeSlider { Minimum = 0, Maximum = 10, LowerValue = 2, UpperValue = 8 };
        var peer = new RangeSliderAutomationPeer(slider);

        Assert.Contains("Range", peer.GetName());
        Assert.Equal(AutomationControlType.Group, peer.GetAutomationControlType());
    }

    [AvaloniaFact]
    public void Range_slider_inverts_horizontal_keys_in_rtl()
    {
        var slider = new RangeSlider
        {
            Minimum = 0,
            Maximum = 100,
            LowerValue = 50,
            UpperValue = 80,
            StepFrequency = 1,
            Focusable = true,
            FlowDirection = Avalonia.Media.FlowDirection.RightToLeft,
        };
        var window = Show(slider);

        try
        {
            slider.Focus();
            Dispatcher.UIThread.RunJobs();

            window.KeyPress(Key.Left, RawInputModifiers.None, PhysicalKey.ArrowLeft, null);
            Dispatcher.UIThread.RunJobs();
            Assert.True(slider.LowerValue > 50);

            window.KeyPress(Key.Right, RawInputModifiers.None, PhysicalKey.ArrowRight, null);
            Dispatcher.UIThread.RunJobs();
            Assert.Equal(50, slider.LowerValue);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Split_button_invokes_command()
    {
        var invoked = 0;
        var split = new SplitButton
        {
            Content = "Send",
            Command = new TestCommand(() => invoked++),
        };
        var window = Show(split);

        try
        {
            Dispatcher.UIThread.RunJobs();
            var primary = split.GetVisualDescendants().OfType<Control>().Single(c => c.Name == "PART_Primary");
            Click(window, primary);
            Assert.Equal(1, invoked);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Split_button_automation_peer_is_split_button()
    {
        var split = new SplitButton { Content = "Send" };
        var peer = new SplitButtonAutomationPeer(split);

        Assert.Equal(AutomationControlType.SplitButton, peer.GetAutomationControlType());
        Assert.Equal("Send", peer.GetName());
    }

    [AvaloniaFact]
    public void Button_group_defaults()
    {
        var group = new ButtonGroup();
        Assert.Equal(ButtonGroupMode.Standard, group.Mode);
        Assert.Equal(ButtonGroupSelectionMode.Single, group.SelectionMode);
        Assert.Equal(-1, group.SelectedIndex);
    }

    [AvaloniaFact]
    public void Button_group_automation_peer_is_group()
    {
        var group = new ButtonGroup();
        var peer = new ButtonGroupAutomationPeer(group);
        Assert.Equal(AutomationControlType.Group, peer.GetAutomationControlType());
        Assert.Equal("ButtonGroup", peer.GetClassName());
    }

    [AvaloniaFact]
    public void Button_group_connected_single_selection_tracks_index()
    {
        var a = new ToggleButton { Content = "Day" };
        var b = new ToggleButton { Content = "Week" };
        var c = new ToggleButton { Content = "Month" };
        var group = new ButtonGroup
        {
            Mode = ButtonGroupMode.Connected,
            SelectionMode = ButtonGroupSelectionMode.Single,
        };
        group.Items.Add(a);
        group.Items.Add(b);
        group.Items.Add(c);
        var window = Show(group);

        try
        {
            Click(window, b);
            Assert.Equal(1, group.SelectedIndex);
            Assert.False(a.IsChecked);
            Assert.True(b.IsChecked);
            Assert.False(c.IsChecked);

            Click(window, c);
            Assert.Equal(2, group.SelectedIndex);
            Assert.False(b.IsChecked);
            Assert.True(c.IsChecked);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Button_group_connected_multi_selection_tracks_indices()
    {
        var a = new ToggleButton { Content = "A" };
        var b = new ToggleButton { Content = "B" };
        var c = new ToggleButton { Content = "C" };
        var group = new ButtonGroup
        {
            Mode = ButtonGroupMode.Connected,
            SelectionMode = ButtonGroupSelectionMode.Multi,
        };
        group.Items.Add(a);
        group.Items.Add(b);
        group.Items.Add(c);
        var window = Show(group);

        try
        {
            Click(window, a);
            Click(window, c);

            Assert.True(a.IsChecked);
            Assert.False(b.IsChecked);
            Assert.True(c.IsChecked);

            var selected = group.SelectedIndices;
            Assert.NotNull(selected);
            Assert.Contains(0, selected!.Cast<object>());
            Assert.Contains(2, selected.Cast<object>());
            Assert.DoesNotContain(1, selected.Cast<object>());
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Button_group_standard_mode_does_not_force_selection()
    {
        var a = new ToggleButton { Content = "A" };
        var b = new ToggleButton { Content = "B" };
        var group = new ButtonGroup
        {
            Mode = ButtonGroupMode.Standard,
            SelectionMode = ButtonGroupSelectionMode.Single,
        };
        group.Items.Add(a);
        group.Items.Add(b);
        var window = Show(group);

        try
        {
            Click(window, a);
            Click(window, b);

            // Standard mode leaves toggles independent.
            Assert.True(a.IsChecked);
            Assert.True(b.IsChecked);
            Assert.Equal(-1, group.SelectedIndex);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Connected_button_group_applies_segmented_corner_radii()
    {
        var group = new ButtonGroup
        {
            Mode = ButtonGroupMode.Connected,
            SelectionMode = ButtonGroupSelectionMode.Single,
            Items =
            {
                new ToggleButton { Content = "Day" },
                new ToggleButton { Content = "Week" },
                new ToggleButton { Content = "Month" },
            }
        };

        var window = Show(group);

        try
        {
            Dispatcher.UIThread.RunJobs();

            var first = Assert.IsAssignableFrom<TemplatedControl>(group.ContainerFromIndex(0));
            var middle = Assert.IsAssignableFrom<TemplatedControl>(group.ContainerFromIndex(1));
            var last = Assert.IsAssignableFrom<TemplatedControl>(group.ContainerFromIndex(2));

            Assert.Equal(new CornerRadius(9999, 8, 8, 9999), first.CornerRadius);
            Assert.Equal(new CornerRadius(8), middle.CornerRadius);
            Assert.Equal(new CornerRadius(8, 9999, 9999, 8), last.CornerRadius);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Connected_button_group_restores_corner_radii_in_standard_mode()
    {
        var first = new ToggleButton { Content = "Day" };
        var middle = new ToggleButton { Content = "Week" };
        var last = new ToggleButton { Content = "Month" };

        var group = new ButtonGroup
        {
            Mode = ButtonGroupMode.Standard,
            Items = { first, middle, last }
        };

        var window = Show(group);

        try
        {
            Dispatcher.UIThread.RunJobs();
            var originalFirst = first.CornerRadius;
            var originalLast = last.CornerRadius;

            group.Mode = ButtonGroupMode.Connected;
            Dispatcher.UIThread.RunJobs();
            Assert.Equal(new CornerRadius(9999, 8, 8, 9999), first.CornerRadius);

            group.Mode = ButtonGroupMode.Standard;
            Dispatcher.UIThread.RunJobs();

            Assert.Equal(originalFirst, first.CornerRadius);
            Assert.Equal(originalLast, last.CornerRadius);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Connected_button_group_mirrors_corner_radii_in_rtl()
    {
        var group = new ButtonGroup
        {
            Mode = ButtonGroupMode.Connected,
            FlowDirection = Avalonia.Media.FlowDirection.RightToLeft,
            Items =
            {
                new ToggleButton { Content = "Day" },
                new ToggleButton { Content = "Week" },
                new ToggleButton { Content = "Month" },
            }
        };

        var window = Show(group);

        try
        {
            Dispatcher.UIThread.RunJobs();

            var first = Assert.IsAssignableFrom<TemplatedControl>(group.ContainerFromIndex(0));
            var last = Assert.IsAssignableFrom<TemplatedControl>(group.ContainerFromIndex(2));

            Assert.Equal(new CornerRadius(8, 9999, 9999, 8), first.CornerRadius);
            Assert.Equal(new CornerRadius(9999, 8, 8, 9999), last.CornerRadius);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Connected_button_group_selected_item_uses_full_corner_radius()
    {
        var a = new ToggleButton { Content = "Day" };
        var b = new ToggleButton { Content = "Week" };
        var c = new ToggleButton { Content = "Month" };
        var group = new ButtonGroup
        {
            Mode = ButtonGroupMode.Connected,
            SelectionMode = ButtonGroupSelectionMode.Single,
            Items = { a, b, c }
        };

        var window = Show(group);

        try
        {
            Dispatcher.UIThread.RunJobs();
            Click(window, b);
            Dispatcher.UIThread.RunJobs();

            Assert.Equal(new CornerRadius(9999, 8, 8, 9999), a.CornerRadius);
            Assert.Equal(new CornerRadius(9999), b.CornerRadius);
            Assert.Equal(new CornerRadius(8, 9999, 9999, 8), c.CornerRadius);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void SegmentedButton_automation_peer_exposes_list_type()
    {
        var control = new SegmentedButton();
        var peer = new SegmentedButtonAutomationPeer(control);

        Assert.Equal(AutomationControlType.List, peer.GetAutomationControlType());
    }

    [AvaloniaFact]
    public void ChipGroup_automation_peer_exposes_list_type()
    {
        var control = new ChipGroup();
        var peer = new ChipGroupAutomationPeer(control);

        Assert.Equal(AutomationControlType.List, peer.GetAutomationControlType());
    }

    private static Window Show(Control control)
    {
        var window = new Window { Width = 640, Height = 320, Content = control };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        return window;
    }

    private static void Click(Window window, Control target)
    {
        var point = target.TranslatePoint(new Avalonia.Point(target.Bounds.Width / 2, target.Bounds.Height / 2), window)
            ?? new Avalonia.Point(10, 10);
        window.MouseDown(point, MouseButton.Left);
        window.MouseUp(point, MouseButton.Left);
        Dispatcher.UIThread.RunJobs();
    }

    private sealed class TestCommand(Action action) : System.Windows.Input.ICommand
    {
        public event EventHandler? CanExecuteChanged { add { } remove { } }
        public bool CanExecute(object? parameter) => true;
        public void Execute(object? parameter) => action();
    }
}
