using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using MavUI.Controls;
using Button = MavUI.Controls.Button;

namespace MavUI.VisualTests;

/// <summary>
/// The control set the golden tests render. Kept deliberately small so a baseline diff points
/// at a real regression instead of unrelated layout drift.
/// </summary>
internal static class ControlFixture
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

        panel.Children.Add(Heading("Buttons"));

        var buttons = new WrapPanel { Orientation = Orientation.Horizontal, ItemSpacing = 8, LineSpacing = 8 };
        buttons.Children.Add(new Button { Variant = ButtonVariant.Filled, Content = "Filled" });
        buttons.Children.Add(new Button { Variant = ButtonVariant.Tonal, Content = "Tonal" });
        buttons.Children.Add(new Button { Variant = ButtonVariant.Outlined, Content = "Outlined" });
        buttons.Children.Add(new Button { Variant = ButtonVariant.Text, Content = "Text" });
        buttons.Children.Add(new Button { Variant = ButtonVariant.Elevated, Content = "Elevated" });
        buttons.Children.Add(new Button { Variant = ButtonVariant.Filled, Content = "Leading icon", LeadingIcon = Icons.Add.ToGlyph() });
        buttons.Children.Add(new Button { Variant = ButtonVariant.Filled, Content = "Disabled", IsEnabled = false });
        panel.Children.Add(buttons);

        panel.Children.Add(Heading("Icon buttons"));

        var iconButtons = new WrapPanel { Orientation = Orientation.Horizontal, ItemSpacing = 8, LineSpacing = 8 };
        iconButtons.Children.Add(new IconButton { Icon = Icons.Favorite.ToGlyph() });
        iconButtons.Children.Add(new IconButton { Variant = IconButtonVariant.Filled, Icon = Icons.Settings.ToGlyph() });
        iconButtons.Children.Add(new IconButton { Variant = IconButtonVariant.Tonal, Icon = Icons.Bookmark.ToGlyph() });
        iconButtons.Children.Add(new IconButton { Variant = IconButtonVariant.Outlined, Icon = Icons.Edit.ToGlyph() });
        iconButtons.Children.Add(new IconButton
        {
            IsToggle = true,
            IsChecked = true,
            Variant = IconButtonVariant.Tonal,
            Icon = Icons.Favorite.ToGlyph(),
        });
        panel.Children.Add(iconButtons);

        panel.Children.Add(Heading("Cards"));

        var cards = new WrapPanel { Orientation = Orientation.Horizontal, ItemSpacing = 12, LineSpacing = 12 };
        cards.Children.Add(Card(CardVariant.Filled, "Filled card"));
        cards.Children.Add(Card(CardVariant.Elevated, "Elevated card"));
        cards.Children.Add(Card(CardVariant.Outlined, "Outlined card"));
        panel.Children.Add(cards);

        panel.Children.Add(Heading("Typography"));

        panel.Children.Add(Text("Headline small", TypeStyle.HeadlineSmall));
        panel.Children.Add(Text("Body medium, the default reading size.", TypeStyle.BodyMedium));
        panel.Children.Add(Text("LABEL LARGE", TypeStyle.LabelLarge));

        return root;
    }

    private static TextBlock Heading(string text)
    {
        var block = new TextBlock { Text = text, Opacity = 0.7 };
        Typography.SetStyle(block, TypeStyle.TitleSmall);
        return block;
    }

    private static TextBlock Text(string text, TypeStyle style)
    {
        var block = new TextBlock { Text = text };
        Typography.SetStyle(block, style);
        return block;
    }

    private static Card Card(CardVariant variant, string title) =>
        new()
        {
            Variant = variant,
            Width = 200,
            Content = new StackPanel
            {
                Spacing = 4,
                Children =
                {
                    new TextBlock { Text = title, FontWeight = FontWeight.Medium },
                    new TextBlock
                    {
                        Text = "Container content at body size.",
                        FontSize = 12,
                    },
                },
            },
        };
}
