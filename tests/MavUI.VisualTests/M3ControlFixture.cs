using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using MavUI.Controls;
using Button = MavUI.Controls.Button;
using SplitButton = MavUI.Controls.SplitButton;

namespace MavUI.VisualTests;

/// <summary>
/// M3 composite controls fixture for golden tests. Deterministic (no open menus, no indeterminate animation).
/// </summary>
internal static class M3ControlFixture
{
    internal static Control Build()
    {
        var root = new Surface
        {
            Tone = SurfaceTone.Surface,
            ContentPadding = new Thickness(24),
            Content = new StackPanel { Spacing = 20 },
        };

        var panel = (StackPanel)root.Content!;

        panel.Children.Add(Heading("Chips"));

        var chips = new WrapPanel { Orientation = Orientation.Horizontal, ItemSpacing = 8, LineSpacing = 8 };
        chips.Children.Add(new Chip { Label = "Assist", Variant = ChipVariant.Assist, LeadingIcon = Icons.Add.ToGlyph() });
        chips.Children.Add(new Chip { Label = "Filter", Variant = ChipVariant.Filter });
        chips.Children.Add(new Chip { Label = "Selected", Variant = ChipVariant.Filter, IsSelected = true });
        chips.Children.Add(new Chip { Label = "Input", Variant = ChipVariant.Input, TrailingIcon = Icons.Close.ToGlyph() });
        chips.Children.Add(new Chip { Label = "Suggestion", Variant = ChipVariant.Suggestion });
        chips.Children.Add(new Chip { Label = "Elevated", Variant = ChipVariant.Assist, IsElevated = true });
        panel.Children.Add(chips);

        panel.Children.Add(Heading("Chip group"));

        var group = new ChipGroup { SelectionMode = ChipGroupSelectionMode.Single };
        group.Items.Add(new Chip { Label = "Day", Variant = ChipVariant.Filter });
        group.Items.Add(new Chip { Label = "Week", Variant = ChipVariant.Filter, IsSelected = true });
        group.Items.Add(new Chip { Label = "Month", Variant = ChipVariant.Filter });
        panel.Children.Add(group);

        panel.Children.Add(Heading("Segmented button"));

        var segmented = new SegmentedButton { SelectedIndex = 0 };
        segmented.Items.Add(new SegmentedButtonItem { Content = "Day" });
        segmented.Items.Add(new SegmentedButtonItem { Content = "Week" });
        segmented.Items.Add(new SegmentedButtonItem { Content = "Month" });
        panel.Children.Add(segmented);

        panel.Children.Add(Heading("Range slider"));

        panel.Children.Add(new RangeSlider
        {
            Minimum = 0,
            Maximum = 100,
            LowerValue = 20,
            UpperValue = 80,
            Width = 360,
            HorizontalAlignment = HorizontalAlignment.Left,
        });

        panel.Children.Add(Heading("Button group and split button"));

        var actions = new WrapPanel { Orientation = Orientation.Horizontal, ItemSpacing = 12, LineSpacing = 12 };
        var buttonGroup = new ButtonGroup();
        buttonGroup.Items.Add(new Button { Content = "Save", Variant = ButtonVariant.Tonal });
        buttonGroup.Items.Add(new Button { Content = "Cancel", Variant = ButtonVariant.Outlined });
        actions.Children.Add(buttonGroup);

        actions.Children.Add(new SplitButton { Content = "Send" });
        actions.Children.Add(new SplitButton { Content = "Edit", Variant = ButtonVariant.Outlined });
        panel.Children.Add(actions);

        return root;
    }

    private static TextBlock Heading(string text)
    {
        var block = new TextBlock { Text = text, Opacity = 0.7 };
        Typography.SetStyle(block, TypeStyle.TitleSmall);
        return block;
    }
}
