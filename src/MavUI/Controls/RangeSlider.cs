using System;
using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Automation.Peers;
using Avalonia.Controls.Primitives;
using Avalonia.Input;

namespace MavUI.Controls;

/// <summary>
/// Material Design 3 range slider. The user selects a lower and upper value on a shared track.
/// </summary>
[PseudoClasses(":dragging")]
public class RangeSlider : TemplatedControl
{
    /// <summary>Defines the <see cref="LowerValue"/> property.</summary>
    public static readonly StyledProperty<double> LowerValueProperty =
        AvaloniaProperty.Register<RangeSlider, double>(nameof(LowerValue));

    /// <summary>Defines the <see cref="UpperValue"/> property.</summary>
    public static readonly StyledProperty<double> UpperValueProperty =
        AvaloniaProperty.Register<RangeSlider, double>(nameof(UpperValue), 100);

    /// <summary>Defines the <see cref="Minimum"/> property.</summary>
    public static readonly StyledProperty<double> MinimumProperty =
        AvaloniaProperty.Register<RangeSlider, double>(nameof(Minimum));

    /// <summary>Defines the <see cref="Maximum"/> property.</summary>
    public static readonly StyledProperty<double> MaximumProperty =
        AvaloniaProperty.Register<RangeSlider, double>(nameof(Maximum), 100);

    /// <summary>Defines the <see cref="StepFrequency"/> property. Zero means continuous.</summary>
    public static readonly StyledProperty<double> StepFrequencyProperty =
        AvaloniaProperty.Register<RangeSlider, double>(nameof(StepFrequency));

    /// <summary>Defines the <see cref="ShowValueLabel"/> property.</summary>
    public static readonly StyledProperty<bool> ShowValueLabelProperty =
        AvaloniaProperty.Register<RangeSlider, bool>(nameof(ShowValueLabel));

    private Grid? _area;
    private Border? _active;
    private Border? _lowerThumb;
    private Border? _upperThumb;
    private TextBlock? _lowerLabel;
    private TextBlock? _upperLabel;
    private bool _dragLower;
    private bool _dragUpper;

    static RangeSlider()
    {
        LowerValueProperty.Changed.AddClassHandler<RangeSlider>(static (slider, _) => slider.OnRangeChanged(changedLower: true));
        UpperValueProperty.Changed.AddClassHandler<RangeSlider>(static (slider, _) => slider.OnRangeChanged(changedLower: false));
        MinimumProperty.Changed.AddClassHandler<RangeSlider>(static (slider, _) => slider.OnRangeChanged(changedLower: null));
        MaximumProperty.Changed.AddClassHandler<RangeSlider>(static (slider, _) => slider.OnRangeChanged(changedLower: null));
        StepFrequencyProperty.Changed.AddClassHandler<RangeSlider>(static (slider, _) => slider.OnRangeChanged(changedLower: null));
        ShowValueLabelProperty.Changed.AddClassHandler<RangeSlider>(static (slider, _) => slider.UpdateVisuals());
    }

    /// <summary>Gets or sets the lower selected value.</summary>
    public double LowerValue
    {
        get => GetValue(LowerValueProperty);
        set => SetValue(LowerValueProperty, value);
    }

    /// <summary>Gets or sets the upper selected value.</summary>
    public double UpperValue
    {
        get => GetValue(UpperValueProperty);
        set => SetValue(UpperValueProperty, value);
    }

    /// <summary>Gets or sets the minimum value.</summary>
    public double Minimum
    {
        get => GetValue(MinimumProperty);
        set => SetValue(MinimumProperty, value);
    }

    /// <summary>Gets or sets the maximum value.</summary>
    public double Maximum
    {
        get => GetValue(MaximumProperty);
        set => SetValue(MaximumProperty, value);
    }

    /// <summary>Gets or sets the snap increment, or zero for continuous.</summary>
    public double StepFrequency
    {
        get => GetValue(StepFrequencyProperty);
        set => SetValue(StepFrequencyProperty, value);
    }

    /// <summary>Gets or sets whether current values are shown above thumbs.</summary>
    public bool ShowValueLabel
    {
        get => GetValue(ShowValueLabelProperty);
        set => SetValue(ShowValueLabelProperty, value);
    }

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(RangeSlider);

    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer() => new RangeSliderAutomationPeer(this);

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);

        if (_area is not null)
            _area.SizeChanged -= OnAreaSizeChanged;

        _area = e.NameScope.Find<Grid>("PART_Area");
        _active = e.NameScope.Find<Border>("PART_Active");
        _lowerThumb = e.NameScope.Find<Border>("PART_LowerThumb");
        _upperThumb = e.NameScope.Find<Border>("PART_UpperThumb");
        _lowerLabel = e.NameScope.Find<TextBlock>("PART_LowerLabel");
        _upperLabel = e.NameScope.Find<TextBlock>("PART_UpperLabel");

        if (_area is not null)
            _area.SizeChanged += OnAreaSizeChanged;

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

        var x = e.GetPosition(_area).X;
        var value = ValueFromPoint(x);
        var distLower = Math.Abs(value - LowerValue);
        var distUpper = Math.Abs(value - UpperValue);
        _dragLower = distLower <= distUpper;
        _dragUpper = !_dragLower;
        PseudoClasses.Set(":dragging", true);
        e.Pointer.Capture(this);
        SetDraggedValue(value);
        e.Handled = true;
    }

    /// <inheritdoc />
    protected override void OnPointerMoved(PointerEventArgs e)
    {
        base.OnPointerMoved(e);

        if ((!_dragLower && !_dragUpper) || _area is null)
            return;

        SetDraggedValue(ValueFromPoint(e.GetPosition(_area).X));
        e.Handled = true;
    }

    /// <inheritdoc />
    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        base.OnPointerReleased(e);
        EndDrag(e.Pointer);
    }

    /// <inheritdoc />
    protected override void OnPointerCaptureLost(PointerCaptureLostEventArgs e)
    {
        base.OnPointerCaptureLost(e);
        _dragLower = _dragUpper = false;
        PseudoClasses.Set(":dragging", false);
    }

    private void EndDrag(IPointer pointer)
    {
        if (!_dragLower && !_dragUpper)
            return;

        _dragLower = _dragUpper = false;
        PseudoClasses.Set(":dragging", false);
        pointer.Capture(null);
    }

    /// <inheritdoc />
    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (!IsEnabled)
            return;

        var step = StepFrequency > 0 ? StepFrequency : (Maximum - Minimum) / 100;
        var handled = true;
        var rtl = FlowDirection == Avalonia.Media.FlowDirection.RightToLeft;
        var decreaseKey = rtl ? Key.Right : Key.Left;
        var increaseKey = rtl ? Key.Left : Key.Right;

        switch (e.Key)
        {
            case Key key when key == decreaseKey:
            case Key.Down:
                SetCurrentValue(LowerValueProperty, Snap(LowerValue - step));
                break;
            case Key key when key == increaseKey:
            case Key.Up:
                SetCurrentValue(LowerValueProperty, Snap(LowerValue + step));
                break;
            case Key.PageDown:
                SetCurrentValue(UpperValueProperty, Snap(UpperValue - step));
                break;
            case Key.PageUp:
                SetCurrentValue(UpperValueProperty, Snap(UpperValue + step));
                break;
            case Key.Home:
                SetCurrentValue(rtl ? UpperValueProperty : LowerValueProperty, Minimum);
                break;
            case Key.End:
                SetCurrentValue(rtl ? LowerValueProperty : UpperValueProperty, Maximum);
                break;
            default:
                handled = false;
                break;
        }

        if (handled)
            e.Handled = true;
    }

    private void OnAreaSizeChanged(object? sender, SizeChangedEventArgs e) => UpdateVisuals();

    private double ValueFromPoint(double x)
    {
        if (_area is null)
            return Minimum;

        var width = _area.Bounds.Width;
        if (width <= 0)
            return Minimum;

        var fraction = Math.Clamp(x / width, 0, 1);
        if (FlowDirection == Avalonia.Media.FlowDirection.RightToLeft)
            fraction = 1 - fraction;
        return Snap(Minimum + fraction * (Maximum - Minimum));
    }

    private void SetDraggedValue(double value)
    {
        value = Snap(value);
        if (_dragLower)
            SetCurrentValue(LowerValueProperty, Math.Min(value, UpperValue));
        else
            SetCurrentValue(UpperValueProperty, Math.Max(value, LowerValue));
    }

    private double Snap(double value)
    {
        value = Math.Clamp(value, Minimum, Maximum);
        if (StepFrequency <= 0)
            return value;

        var steps = Math.Round((value - Minimum) / StepFrequency);
        return Math.Clamp(Minimum + steps * StepFrequency, Minimum, Maximum);
    }

    private void OnRangeChanged(bool? changedLower)
    {
        var min = Minimum;
        var max = Maximum;
        if (max < min)
        {
            max = min;
            SetCurrentValue(MaximumProperty, max);
        }

        var lower = Math.Clamp(Snap(LowerValue), min, max);
        var upper = Math.Clamp(Snap(UpperValue), min, max);
        if (lower > upper)
        {
            if (changedLower == true)
                upper = lower;
            else if (changedLower == false)
                lower = upper;
            else
                lower = upper;
        }

        if (!DoubleEquals(lower, LowerValue))
        {
            SetCurrentValue(LowerValueProperty, lower);
            return;
        }

        if (!DoubleEquals(upper, UpperValue))
        {
            SetCurrentValue(UpperValueProperty, upper);
            return;
        }

        UpdateVisuals();
    }

    private static bool DoubleEquals(double a, double b) => Math.Abs(a - b) < 0.000001;

    private void UpdateVisuals()
    {
        var range = Maximum - Minimum;
        var lowerFraction = range > 0 ? Math.Clamp((LowerValue - Minimum) / range, 0, 1) : 0;
        var upperFraction = range > 0 ? Math.Clamp((UpperValue - Minimum) / range, 0, 1) : 0;

        if (lowerFraction > upperFraction)
        {
            (lowerFraction, upperFraction) = (upperFraction, lowerFraction);
        }

        if (_lowerLabel is not null)
        {
            _lowerLabel.IsVisible = ShowValueLabel;
            _lowerLabel.Text = LowerValue.ToString("0.##", CultureInfo.CurrentCulture);
        }

        if (_upperLabel is not null)
        {
            _upperLabel.IsVisible = ShowValueLabel;
            _upperLabel.Text = UpperValue.ToString("0.##", CultureInfo.CurrentCulture);
        }

        if (_area is null || _lowerThumb is null || _upperThumb is null || _active is null)
            return;

        var width = _area.Bounds.Width;
        if (width <= 0)
            return;

        var thumbSize = _lowerThumb.Bounds.Width > 0 ? _lowerThumb.Bounds.Width : _lowerThumb.Width;
        if (double.IsNaN(thumbSize) || thumbSize <= 0)
            thumbSize = 20;

        var rtl = FlowDirection == Avalonia.Media.FlowDirection.RightToLeft;
        var lowerVisual = rtl ? 1 - lowerFraction : lowerFraction;
        var upperVisual = rtl ? 1 - upperFraction : upperFraction;

        var lowerX = lowerVisual * Math.Max(0, width - thumbSize);
        var upperX = upperVisual * Math.Max(0, width - thumbSize);

        _lowerThumb.Margin = new Thickness(lowerX, 0, 0, 0);
        _upperThumb.Margin = new Thickness(upperX, 0, 0, 0);

        var lowerActive = Math.Min(lowerVisual, upperVisual) * width;
        var upperActive = Math.Max(lowerVisual, upperVisual) * width;
        _active.Margin = new Thickness(lowerActive, 0, 0, 0);
        _active.Width = Math.Max(0, upperActive - lowerActive);

        if (_lowerLabel is not null)
            _lowerLabel.Margin = new Thickness(lowerX, 0, 0, 0);

        if (_upperLabel is not null)
            _upperLabel.Margin = new Thickness(upperX, 0, 0, 0);
    }
}
