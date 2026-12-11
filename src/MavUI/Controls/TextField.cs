using Avalonia;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Interactivity;

namespace MavUI.Controls;

/// <summary>Material Design 3 text field container variants.</summary>
public enum TextFieldVariant
{
    /// <summary>Tonal container with a filled background.</summary>
    Filled,

    /// <summary>Transparent container with an outline.</summary>
    Outlined,
}

/// <summary>
/// Material Design 3 text field. The control is the container and the label; the editing surface
/// is a <see cref="TextBox"/> in the template, so selection, IME and platform text input keep
/// their normal behaviour.
/// </summary>
[PseudoClasses(":filled", ":outlined", ":error", ":floating", ":empty", ":readonly")]
public class TextField : TemplatedControl
{
    /// <summary>Defines the <see cref="Variant"/> property.</summary>
    public static readonly StyledProperty<TextFieldVariant> VariantProperty =
        AvaloniaProperty.Register<TextField, TextFieldVariant>(nameof(Variant));

    /// <summary>Defines the <see cref="Label"/> property.</summary>
    public static readonly StyledProperty<string?> LabelProperty =
        AvaloniaProperty.Register<TextField, string?>(nameof(Label));

    /// <summary>Defines the <see cref="Placeholder"/> property.</summary>
    public static readonly StyledProperty<string?> PlaceholderProperty =
        AvaloniaProperty.Register<TextField, string?>(nameof(Placeholder));

    /// <summary>Defines the <see cref="Text"/> property.</summary>
    public static readonly StyledProperty<string?> TextProperty =
        AvaloniaProperty.Register<TextField, string?>(
            nameof(Text),
            defaultBindingMode: BindingMode.TwoWay);

    /// <summary>Defines the <see cref="SupportingText"/> property.</summary>
    public static readonly StyledProperty<string?> SupportingTextProperty =
        AvaloniaProperty.Register<TextField, string?>(nameof(SupportingText));

    /// <summary>Defines the <see cref="ErrorText"/> property.</summary>
    public static readonly StyledProperty<string?> ErrorTextProperty =
        AvaloniaProperty.Register<TextField, string?>(nameof(ErrorText));

    /// <summary>Defines the <see cref="IsError"/> property.</summary>
    public static readonly StyledProperty<bool> IsErrorProperty =
        AvaloniaProperty.Register<TextField, bool>(nameof(IsError));

    /// <summary>Defines the <see cref="LeadingIcon"/> property.</summary>
    public static readonly StyledProperty<string?> LeadingIconProperty =
        AvaloniaProperty.Register<TextField, string?>(nameof(LeadingIcon));

    /// <summary>Defines the <see cref="TrailingIcon"/> property.</summary>
    public static readonly StyledProperty<string?> TrailingIconProperty =
        AvaloniaProperty.Register<TextField, string?>(nameof(TrailingIcon));

    /// <summary>Defines the <see cref="Prefix"/> property.</summary>
    public static readonly StyledProperty<string?> PrefixProperty =
        AvaloniaProperty.Register<TextField, string?>(nameof(Prefix));

    /// <summary>Defines the <see cref="Suffix"/> property.</summary>
    public static readonly StyledProperty<string?> SuffixProperty =
        AvaloniaProperty.Register<TextField, string?>(nameof(Suffix));

    /// <summary>Defines the <see cref="IsReadOnly"/> property.</summary>
    public static readonly StyledProperty<bool> IsReadOnlyProperty =
        AvaloniaProperty.Register<TextField, bool>(nameof(IsReadOnly));

    /// <summary>Defines the <see cref="IsClearable"/> property.</summary>
    public static readonly StyledProperty<bool> IsClearableProperty =
        AvaloniaProperty.Register<TextField, bool>(nameof(IsClearable));

    /// <summary>Defines the <see cref="MaxLength"/> property. Zero means unlimited.</summary>
    public static readonly StyledProperty<int> MaxLengthProperty =
        AvaloniaProperty.Register<TextField, int>(nameof(MaxLength));

    /// <summary>Defines the <see cref="ContentPadding"/> property.</summary>
    public static readonly StyledProperty<Thickness> ContentPaddingProperty =
        AvaloniaProperty.Register<TextField, Thickness>(nameof(ContentPadding));

    private TextBox? _textBox;
    private Avalonia.Controls.Button? _clearButton;
    private Icon? _leadingIcon;
    private Icon? _trailingIcon;
    private TextBlock? _prefixText;
    private TextBlock? _suffixText;
    private TextBlock? _supportingText;
    private TextBlock? _errorText;
    private Panel? _messagesPanel;
    private TextBlock? _labelText;
    private bool _syncing;

    static TextField()
    {
        VariantProperty.Changed.AddClassHandler<TextField>(static (field, _) => field.UpdateState());
        TextProperty.Changed.AddClassHandler<TextField>(static (field, _) => field.SyncText());
        LabelProperty.Changed.AddClassHandler<TextField>(static (field, _) => field.UpdateTexts());
        PlaceholderProperty.Changed.AddClassHandler<TextField>(static (field, _) => field.UpdateTexts());
        SupportingTextProperty.Changed.AddClassHandler<TextField>(static (field, _) => field.UpdateTexts());
        ErrorTextProperty.Changed.AddClassHandler<TextField>(static (field, _) => field.UpdateTexts());
        IsErrorProperty.Changed.AddClassHandler<TextField>(static (field, _) => field.UpdateState());
        LeadingIconProperty.Changed.AddClassHandler<TextField>(static (field, _) => field.UpdateIcons());
        TrailingIconProperty.Changed.AddClassHandler<TextField>(static (field, _) => field.UpdateIcons());
        IsReadOnlyProperty.Changed.AddClassHandler<TextField>(static (field, _) => field.UpdateState());
        IsClearableProperty.Changed.AddClassHandler<TextField>(static (field, _) => field.UpdateState());
        MaxLengthProperty.Changed.AddClassHandler<TextField>(static (field, _) => field.UpdateTextBox());
    }

    /// <summary>Gets or sets the container variant.</summary>
    public TextFieldVariant Variant
    {
        get => GetValue(VariantProperty);
        set => SetValue(VariantProperty, value);
    }

    /// <summary>Gets or sets the floating label.</summary>
    public string? Label
    {
        get => GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }

    /// <summary>Gets or sets the placeholder shown while the field is empty and focused.</summary>
    public string? Placeholder
    {
        get => GetValue(PlaceholderProperty);
        set => SetValue(PlaceholderProperty, value);
    }

    /// <summary>Gets or sets the text. Two-way by default.</summary>
    public string? Text
    {
        get => GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    /// <summary>Gets or sets the helper text below the field.</summary>
    public string? SupportingText
    {
        get => GetValue(SupportingTextProperty);
        set => SetValue(SupportingTextProperty, value);
    }

    /// <summary>Gets or sets the error text shown instead of the supporting text.</summary>
    public string? ErrorText
    {
        get => GetValue(ErrorTextProperty);
        set => SetValue(ErrorTextProperty, value);
    }

    /// <summary>Gets or sets whether the field is in the error state.</summary>
    public bool IsError
    {
        get => GetValue(IsErrorProperty);
        set => SetValue(IsErrorProperty, value);
    }

    /// <summary>Gets or sets the glyph before the input.</summary>
    public string? LeadingIcon
    {
        get => GetValue(LeadingIconProperty);
        set => SetValue(LeadingIconProperty, value);
    }

    /// <summary>Gets or sets the glyph after the input.</summary>
    public string? TrailingIcon
    {
        get => GetValue(TrailingIconProperty);
        set => SetValue(TrailingIconProperty, value);
    }

    /// <summary>Gets or sets the text shown before the input value, such as a currency sign.</summary>
    public string? Prefix
    {
        get => GetValue(PrefixProperty);
        set => SetValue(PrefixProperty, value);
    }

    /// <summary>Gets or sets the text shown after the input value, such as a unit.</summary>
    public string? Suffix
    {
        get => GetValue(SuffixProperty);
        set => SetValue(SuffixProperty, value);
    }

    /// <summary>Gets or sets whether the text can be edited.</summary>
    public bool IsReadOnly
    {
        get => GetValue(IsReadOnlyProperty);
        set => SetValue(IsReadOnlyProperty, value);
    }

    /// <summary>Gets or sets whether a clear button appears while the field has text.</summary>
    public bool IsClearable
    {
        get => GetValue(IsClearableProperty);
        set => SetValue(IsClearableProperty, value);
    }

    /// <summary>Gets or sets the maximum number of characters, or zero for no limit.</summary>
    public int MaxLength
    {
        get => GetValue(MaxLengthProperty);
        set => SetValue(MaxLengthProperty, value);
    }

    /// <summary>Gets or sets the padding inside the container.</summary>
    public Thickness ContentPadding
    {
        get => GetValue(ContentPaddingProperty);
        set => SetValue(ContentPaddingProperty, value);
    }

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(TextField);

    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer() => new TextFieldAutomationPeer(this);

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);

        if (_textBox is not null)
        {
            _textBox.TextChanged -= OnTextBoxTextChanged;
            _textBox.GotFocus -= OnTextBoxGotFocus;
            _textBox.LostFocus -= OnTextBoxLostFocus;
        }

        if (_clearButton is not null)
            _clearButton.Click -= OnClearClick;

        _textBox = e.NameScope.Find<TextBox>("PART_TextBox");
        _clearButton = e.NameScope.Find<Avalonia.Controls.Button>("PART_Clear");
        _leadingIcon = e.NameScope.Find<Icon>("PART_Leading");
        _trailingIcon = e.NameScope.Find<Icon>("PART_Trailing");
        _prefixText = e.NameScope.Find<TextBlock>("PART_Prefix");
        _suffixText = e.NameScope.Find<TextBlock>("PART_Suffix");
        _supportingText = e.NameScope.Find<TextBlock>("PART_Supporting");
        _errorText = e.NameScope.Find<TextBlock>("PART_Error");
        _messagesPanel = e.NameScope.Find<Panel>("PART_Messages");
        _labelText = e.NameScope.Find<TextBlock>("PART_Label");

        if (_textBox is not null)
        {
            _textBox.TextChanged += OnTextBoxTextChanged;
            _textBox.GotFocus += OnTextBoxGotFocus;
            _textBox.LostFocus += OnTextBoxLostFocus;
        }

        if (_clearButton is not null)
            _clearButton.Click += OnClearClick;

        SyncText();
        UpdateTextBox();
        UpdateTexts();
        UpdateIcons();
        UpdateState();
    }

    private string? CurrentText => _textBox?.Text ?? Text;

    private void OnTextBoxTextChanged(object? sender, TextChangedEventArgs e)
    {
        if (_syncing)
            return;

        _syncing = true;
        SetCurrentValue(TextProperty, _textBox?.Text);
        _syncing = false;
        UpdateState();
    }

    private void OnTextBoxGotFocus(object? sender, FocusChangedEventArgs e) => UpdateState();

    private void OnTextBoxLostFocus(object? sender, FocusChangedEventArgs e) => UpdateState();

    private void OnClearClick(object? sender, RoutedEventArgs e)
    {
        SetCurrentValue(TextProperty, null);
        SyncText();
        _textBox?.Focus();
        UpdateState();
    }

    private void SyncText()
    {
        if (_textBox is null || _syncing || _textBox.Text == Text)
        {
            UpdateState();
            return;
        }

        _syncing = true;
        _textBox.Text = Text;
        _textBox.CaretIndex = _textBox.Text?.Length ?? 0;
        _syncing = false;
        UpdateState();
    }

    private void UpdateTextBox()
    {
        if (_textBox is null)
            return;

        _textBox.IsReadOnly = IsReadOnly;
        _textBox.MaxLength = MaxLength;
        _textBox.PlaceholderText = Placeholder;
    }

    private void UpdateTexts()
    {
        if (_textBox is not null)
            _textBox.PlaceholderText = Placeholder;

        UpdateState();
    }

    private void UpdateIcons()
    {
        if (_leadingIcon is not null)
            _leadingIcon.IsVisible = !string.IsNullOrEmpty(LeadingIcon);

        if (_trailingIcon is not null)
            _trailingIcon.IsVisible = !string.IsNullOrEmpty(TrailingIcon);

        if (_prefixText is not null)
        {
            _prefixText.Text = Prefix;
            _prefixText.IsVisible = !string.IsNullOrEmpty(Prefix);
        }

        if (_suffixText is not null)
        {
            _suffixText.Text = Suffix;
            _suffixText.IsVisible = !string.IsNullOrEmpty(Suffix);
        }
    }

    private void UpdateState()
    {
        var empty = string.IsNullOrEmpty(CurrentText);

        PseudoClasses.Set(":filled", Variant == TextFieldVariant.Filled);
        PseudoClasses.Set(":outlined", Variant == TextFieldVariant.Outlined);
        PseudoClasses.Set(":error", IsError);
        PseudoClasses.Set(":empty", empty);
        PseudoClasses.Set(":readonly", IsReadOnly);
        PseudoClasses.Set(":floating", !empty || _textBox?.IsFocused == true);

        if (_clearButton is not null)
        {
            _clearButton.IsVisible = IsClearable && !empty && !IsReadOnly;
            _clearButton.IsHitTestVisible = _clearButton.IsVisible;
        }

        var showSupporting = !IsError && !string.IsNullOrEmpty(SupportingText);
        var showError = IsError && !string.IsNullOrEmpty(ErrorText);

        if (_supportingText is not null)
        {
            _supportingText.Text = SupportingText;
            _supportingText.IsVisible = showSupporting;
        }

        if (_errorText is not null)
        {
            _errorText.Text = ErrorText;
            _errorText.IsVisible = showError;
        }

        if (_messagesPanel is not null)
            _messagesPanel.IsVisible = showSupporting || showError;

        if (_labelText is not null)
            _labelText.IsVisible = !string.IsNullOrEmpty(Label);
    }
}
