using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
using MavUI.Controls;
using Xunit;

namespace MavUI.Tests;

public class ChipTests
{
    [AvaloniaFact]
    public void Chip_default_variant_is_assist()
    {
        var chip = new Chip { Label = "Assist" };
        Assert.Equal(ChipVariant.Assist, chip.Variant);
    }

    [AvaloniaFact]
    public void Filter_chip_toggles_selection_on_click()
    {
        var chip = new Chip { Label = "Filter", Variant = ChipVariant.Filter };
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
    public void Assist_chip_does_not_toggle_selection_on_click()
    {
        var chip = new Chip { Label = "Assist", Variant = ChipVariant.Assist };
        var window = Show(chip);

        try
        {
            Click(window, chip);
            Assert.False(chip.IsSelected);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Selected_filter_chip_shows_check_icon()
    {
        var chip = new Chip { Label = "Filter", Variant = ChipVariant.Filter, IsSelected = true };
        var window = Show(chip);

        try
        {
            Dispatcher.UIThread.RunJobs();
            var selectedIcon = chip.GetVisualDescendants().OfType<Icon>().Single(i => i.Name == "PART_SelectedIcon");
            Assert.True(selectedIcon.IsVisible);

            chip.IsSelected = false;
            Dispatcher.UIThread.RunJobs();
            Assert.False(selectedIcon.IsVisible);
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
        var point = target.TranslatePoint(new Avalonia.Point(target.Bounds.Width / 2, target.Bounds.Height / 2), window)
            ?? new Avalonia.Point(10, 10);
        window.MouseDown(point, MouseButton.Left);
        window.MouseUp(point, MouseButton.Left);
        Dispatcher.UIThread.RunJobs();
    }
}
