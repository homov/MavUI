using System;
using System.Globalization;
using Avalonia;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;

namespace MavUI.Controls;

/// <summary>
/// Material Design 3 slider. Derives from <see cref="RangeBase"/>, so value coercion, binding and
/// the <see cref="RangeBase.ValueChanged"/> event keep their normal behaviour.
/// </summary>
[PseudoClasses(":dragging", ":empty")]
public class Slider : RangeBase
{
    /// <summary>Defines the <see cref="StepFrequency"/> property. Zero means continuous.</summary>
    public static readonly StyledProperty<double> StepFrequencyProperty =
        AvaloniaProperty.Register<Slider, double>(nameof(StepFrequency));

    /// <summary>Defines the <see cref="ShowValueLabel"/> property.</summary>
    public static readonly StyledProperty<bool> ShowValueLabelProperty =
        AvaloniaProperty.Register<Slider, bool>(nameof(ShowValueLabel));

    /// <summary>Defines the <see cref="TrackThickness"/> property. NaN keeps the density token.</summary>
    public static readonly StyledProperty<double> TrackThicknessProperty =
        AvaloniaProperty.Register<Slider, double>(nameof(TrackThickness), double.NaN);

    private Grid? _area;
    private Border? _track;
    private Border? _active;
    private Border? _thumb;
    private FocusRing? _focusRing;
    private TextBlock? _valueLabel;
    private bool _dragging;

    static Slider()
    {
        ValueProperty.Changed.AddClassHandler<Slider>(static (slider, _) => slider.UpdateVisuals());
        MinimumProperty.Changed.AddClassHandler<Slider>(static (slider, _) => slider.UpdateVisuals());
        MaximumProperty.Changed.AddClassHandler<Slider>(static (slider, _) => slider.UpdateVisuals());
        StepFrequencyProperty.Changed.AddClassHandler<Slider>(static (slider, _) => slider.UpdateVisuals());
        ShowValueLabelProperty.Changed.AddClassHandler<Slider>(static (slider, _) => slider.UpdateVisuals());
        TrackThicknessProperty.Changed.AddClassHandler<Slider>(static (slider, _) => slider.ApplyTrackThickness());
    }

    /// <summary>Gets or sets the increment used by pointer and keyboard input, or zero for continuous.</summary>
    public double StepFrequency
    {
        get => GetValue(StepFrequencyProperty);
        set => SetValue(StepFrequencyProperty, value);
    }

    /// <summary>Gets or sets whether the current value is shown above the thumb.</summary>
    public bool ShowValueLabel
    {
        get => GetValue(ShowValueLabelProperty);
        set => SetValue(ShowValueLabelProperty, value);
    }

    /// <summary>Gets or sets the visible track thickness in pixels; NaN uses the density token.</summary>
    public double TrackThickness
    {
        get => GetValue(TrackThicknessProperty);
        set => SetValue(TrackThicknessProperty, value);
    }

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(Slider);

    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer() => new SliderAutomationPeer(this);

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);

        if (_area is not null)
            _area.SizeChanged -= OnAreaSizeChanged;

        _area = e.NameScope.Find<Grid>("PART_Area");
        _track = e.NameScope.Find<Border>("PART_Track");
        _active = e.NameScope.Find<Border>("PART_Active");
        _thumb = e.NameScope.Find<Border>("PART_Thumb");
        _focusRing = e.NameScope.Find<FocusRing>("PART_FocusRing");
        _valueLabel = e.NameScope.Find<TextBlock>("PART_ValueLabel");

        if (_area is not null)
            _area.SizeChanged += OnAreaSizeChanged;

        ApplyTrackThickness();
        UpdateVisuals();
    }

    /// <inheritdoc />
    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);

        if (!IsEnabled || _area is null ||
            e.GetCurrentPoint(this).Properties.PointerUpdateKind != PointerUpdateKind.LeftButtonPressed)
        {
            return;
        }

        _dragging = true;
        PseudoClasses.Set(":dragging", true);
        e.Pointer.Capture(_area);
        SetValueFromPoint(e.GetPosition(_area).X);
        e.Handled = true;
    }

    /// <inheritdoc />
    protected override void OnPointerMoved(PointerEventArgs e)
    {
        base.OnPointerMoved(e);

        if (!_dragging || _area is null)
            return;

        SetValueFromPoint(e.GetPosition(_area).X);
        e.Handled = true;
    }

    /// <inheritdoc />
    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        base.OnPointerReleased(e);

        if (!_dragging)
            return;

        _dragging = false;
        PseudoClasses.Set(":dragging", false);
        e.Pointer.Capture(null);
        e.Handled = true;
    }

    /// <inheritdoc />
    protected override void OnPointerCaptureLost(PointerCaptureLostEventArgs e)
    {
        base.OnPointerCaptureLost(e);
        _dragging = false;
        PseudoClasses.Set(":dragging", false);
    }

    /// <inheritdoc />
    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (!IsEnabled)
            return;

        var step = StepFrequency > 0 ? StepFrequency : SmallChange;
        var handled = true;

        switch (e.Key)
        {
            case Key.Left:
            case Key.Down:
                SetCurrentValue(ValueProperty, Snap(Value - step));
                break;
            case Key.Right:
            case Key.Up:
                SetCurrentValue(ValueProperty, Snap(Value + step));
                break;
            case Key.PageDown:
                SetCurrentValue(ValueProperty, Snap(Value - LargeChange));
                break;
            case Key.PageUp:
                SetCurrentValue(ValueProperty, Snap(Value + LargeChange));
                break;
            case Key.Home:
                SetCurrentValue(ValueProperty, Minimum);
                break;
            case Key.End:
                SetCurrentValue(ValueProperty, Maximum);
                break;
            default:
                handled = false;
                break;
        }

        if (handled)
            e.Handled = true;
    }

    private void OnAreaSizeChanged(object? sender, SizeChangedEventArgs e) => UpdateVisuals();

    private void SetValueFromPoint(double x)
    {
        if (_area is null)
            return;

        var width = _area.Bounds.Width;
        if (width <= 0)
            return;

        var fraction = Math.Clamp(x / width, 0, 1);
        var value = Minimum + fraction * (Maximum - Minimum);
        SetCurrentValue(ValueProperty, Snap(value));
    }

    private double Snap(double value)
    {
        if (StepFrequency <= 0)
            return value;

        var steps = Math.Round((value - Minimum) / StepFrequency);
        return Minimum + steps * StepFrequency;
    }

    private void ApplyTrackThickness()
    {
        if (_track is null)
            return;

        if (double.IsNaN(TrackThickness) || TrackThickness <= 0)
            _track.ClearValue(HeightProperty);
        else
            _track.Height = TrackThickness;

        if (_active is not null)
        {
            if (double.IsNaN(TrackThickness) || TrackThickness <= 0)
                _active.ClearValue(HeightProperty);
            else
                _active.Height = TrackThickness;
        }
    }

    private void UpdateVisuals()
    {
        var range = Maximum - Minimum;
        var fraction = range > 0 ? Math.Clamp((Value - Minimum) / range, 0, 1) : 0;

        PseudoClasses.Set(":empty", fraction <= 0);

        if (_valueLabel is not null)
        {
            _valueLabel.IsVisible = ShowValueLabel;
            _valueLabel.Text = Value.ToString("0.##", CultureInfo.CurrentCulture);
        }

        if (_area is null || _thumb is null || _active is null)
            return;

        var width = _area.Bounds.Width;
        if (width <= 0)
            return;

        var thumbSize = _thumb.Bounds.Width > 0 ? _thumb.Bounds.Width : _thumb.Width;
        if (double.IsNaN(thumbSize) || thumbSize <= 0)
            thumbSize = 20;

        var offset = fraction * Math.Max(0, width - thumbSize);
        _thumb.Margin = new Thickness(offset, 0, 0, 0);
        _active.Width = Math.Max(0, fraction * width);
        _active.IsVisible = fraction > 0;

        if (_focusRing is not null)
        {
            var ring = thumbSize + 8;
            _focusRing.Margin = new Thickness(offset - 4, -4, 0, 0);
            _focusRing.Width = ring;
            _focusRing.Height = ring;
        }
    }
}
