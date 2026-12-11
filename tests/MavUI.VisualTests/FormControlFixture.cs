using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using MavUI.Controls;
using Button = MavUI.Controls.Button;
using CheckBox = MavUI.Controls.Checkbox;
using RadioButton = MavUI.Controls.RadioButton;
using Slider = MavUI.Controls.Slider;
using Switch = MavUI.Controls.Switch;

namespace MavUI.VisualTests;

/// <summary>
/// M2 form-controls fixture for golden tests. Only deterministic controls (no indeterminate animation).
/// </summary>
internal static class FormControlFixture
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

        panel.Children.Add(Heading("Text fields"));

        var textFields = new WrapPanel { Orientation = Orientation.Horizontal, ItemSpacing = 12, LineSpacing = 12 };
        textFields.Children.Add(new TextField { Width = 240, Label = "Name", Placeholder = "Your name", SupportingText = "Supporting text" });
        textFields.Children.Add(new TextField { Width = 240, Variant = TextFieldVariant.Outlined, Label = "Email", Placeholder = "name@example.com" });
        textFields.Children.Add(new TextField { Width = 240, Label = "Error", Text = "bad", IsError = true, ErrorText = "Invalid value" });
        panel.Children.Add(textFields);

        panel.Children.Add(Heading("Selection"));

        var selection = new WrapPanel { Orientation = Orientation.Horizontal, ItemSpacing = 24, LineSpacing = 12 };
        selection.Children.Add(new StackPanel
        {
            Spacing = 8,
            Children =
            {
                new CheckBox { Label = "Unchecked" },
                new CheckBox { Label = "Checked", IsChecked = true },
                new CheckBox { Label = "Indeterminate", IsChecked = null, IsThreeState = true },
            },
        });
        selection.Children.Add(new StackPanel
        {
            Spacing = 8,
            Children =
            {
                new RadioButton { Label = "Option A", GroupName = "g", IsChecked = true },
                new RadioButton { Label = "Option B", GroupName = "g" },
            },
        });
        selection.Children.Add(new StackPanel
        {
            Spacing = 8,
            Children =
            {
                new Switch { Label = "Off" },
                new Switch { Label = "On", IsChecked = true },
            },
        });
        panel.Children.Add(selection);

        panel.Children.Add(Heading("Slider and progress"));

        var sliderAndProgress = new StackPanel { Spacing = 12, Width = 360, HorizontalAlignment = HorizontalAlignment.Left };
        sliderAndProgress.Children.Add(new Slider { Minimum = 0, Maximum = 100, Value = 40 });
        sliderAndProgress.Children.Add(new ProgressIndicator { Minimum = 0, Maximum = 100, Value = 60, Width = 360 });
        panel.Children.Add(sliderAndProgress);

        var progressRow = new WrapPanel { Orientation = Orientation.Horizontal, ItemSpacing = 16, LineSpacing = 12 };
        progressRow.Children.Add(new ProgressIndicator { Shape = ProgressIndicatorShape.Circular, Minimum = 0, Maximum = 100, Value = 75 });
        panel.Children.Add(progressRow);

        panel.Children.Add(Heading("Badge and divider"));

        var badges = new WrapPanel { Orientation = Orientation.Horizontal, ItemSpacing = 16, LineSpacing = 12 };
        badges.Children.Add(new Badge { Variant = BadgeVariant.Dot });
        badges.Children.Add(new Badge { Variant = BadgeVariant.Small, Value = 3 });
        badges.Children.Add(new Badge { Variant = BadgeVariant.Large, Value = 128 });
        panel.Children.Add(badges);

        panel.Children.Add(new Divider());

        return root;
    }

    private static TextBlock Heading(string text)
    {
        var block = new TextBlock { Text = text, Opacity = 0.7 };
        Typography.SetStyle(block, TypeStyle.TitleSmall);
        return block;
    }
}
