using Avalonia;
using Avalonia.Media;
using IndustrialControls.Primitives;

namespace IndustrialControls.Controls;

/// <summary>
/// 竖向进度条：常用于液位、料位、湿度等场景，支持分段显示、刻度、圆角与渐变填充。
/// </summary>
public class VerticalProgressBar : InstrumentBase
{
    /// <summary>填充方向。</summary>
    public static readonly StyledProperty<BarDirection> DirectionProperty =
        AvaloniaProperty.Register<VerticalProgressBar, BarDirection>(nameof(Direction), BarDirection.BottomToTop);

    /// <summary>条体宽度。</summary>
    public static readonly StyledProperty<double> BarWidthProperty =
        AvaloniaProperty.Register<VerticalProgressBar, double>(nameof(BarWidth), 22d);

    /// <summary>圆角半径。</summary>
    public static readonly StyledProperty<double> CornerRadiusProperty =
        AvaloniaProperty.Register<VerticalProgressBar, double>(nameof(CornerRadius), 8d);

    /// <summary>轨道颜色。</summary>
    public static readonly StyledProperty<IBrush?> TrackBrushProperty =
        AvaloniaProperty.Register<VerticalProgressBar, IBrush?>(nameof(TrackBrush), IndustrialPalette.Track);

    /// <summary>填充颜色，可使用渐变。</summary>
    public static readonly StyledProperty<IBrush?> ProgressBrushProperty =
        AvaloniaProperty.Register<VerticalProgressBar, IBrush?>(nameof(ProgressBrush), IndustrialPalette.Accent);

    /// <summary>是否带柔光。</summary>
    public static readonly StyledProperty<bool> ProgressGlowProperty =
        AvaloniaProperty.Register<VerticalProgressBar, bool>(nameof(ProgressGlow), true);

    /// <summary>是否启用进度动画。</summary>
    public static readonly StyledProperty<bool> IsAnimatedProperty =
        AvaloniaProperty.Register<VerticalProgressBar, bool>(nameof(IsAnimated));

    /// <summary>进度动画样式。</summary>
    public static readonly StyledProperty<AnimationStyle> AnimationStyleProperty =
        AvaloniaProperty.Register<VerticalProgressBar, AnimationStyle>(nameof(AnimationStyle), AnimationStyle.Stripes);

    /// <summary>动画速度倍率（1 表示每秒完成一个循环）。</summary>
    public static readonly StyledProperty<double> AnimationSpeedProperty =
        AvaloniaProperty.Register<VerticalProgressBar, double>(nameof(AnimationSpeed), 1d);

    /// <summary>分段数量；0 表示连续填充。</summary>
    public static readonly StyledProperty<int> SegmentCountProperty =
        AvaloniaProperty.Register<VerticalProgressBar, int>(nameof(SegmentCount), 0);

    /// <summary>分段之间的间距（像素）。</summary>
    public static readonly StyledProperty<double> SegmentGapProperty =
        AvaloniaProperty.Register<VerticalProgressBar, double>(nameof(SegmentGap), 4d);

    /// <summary>是否在顶部显示数值。</summary>
    public static readonly StyledProperty<bool> ShowValueTextProperty =
        AvaloniaProperty.Register<VerticalProgressBar, bool>(nameof(ShowValueText), true);

    /// <summary>数值格式。</summary>
    public static readonly StyledProperty<string?> ValueFormatProperty =
        AvaloniaProperty.Register<VerticalProgressBar, string?>(nameof(ValueFormat), "F0");

    /// <summary>数值后缀（例如 %、L、cm）。</summary>
    public static readonly StyledProperty<string?> UnitProperty =
        AvaloniaProperty.Register<VerticalProgressBar, string?>(nameof(Unit));

    /// <summary>数值字号。</summary>
    public static readonly StyledProperty<double> ValueFontSizeProperty =
        AvaloniaProperty.Register<VerticalProgressBar, double>(nameof(ValueFontSize), 18d);

    /// <summary>数值颜色。</summary>
    public static readonly StyledProperty<IBrush?> ValueBrushProperty =
        AvaloniaProperty.Register<VerticalProgressBar, IBrush?>(nameof(ValueBrush), IndustrialPalette.Text);

    /// <summary>数值字体。</summary>
    public static readonly StyledProperty<FontFamily?> ValueFontFamilyProperty =
        AvaloniaProperty.Register<VerticalProgressBar, FontFamily?>(nameof(ValueFontFamily));

    /// <summary>数值字重。</summary>
    public static readonly StyledProperty<FontWeight> ValueFontWeightProperty =
        AvaloniaProperty.Register<VerticalProgressBar, FontWeight>(nameof(ValueFontWeight), FontWeight.SemiBold);

    /// <summary>是否显示右侧刻度。</summary>
    public static readonly StyledProperty<bool> ShowScaleProperty =
        AvaloniaProperty.Register<VerticalProgressBar, bool>(nameof(ShowScale));

    /// <summary>刻度数量（包含两端）。</summary>
    public static readonly StyledProperty<int> ScaleCountProperty =
        AvaloniaProperty.Register<VerticalProgressBar, int>(nameof(ScaleCount), 5);

    /// <summary>刻度线长度。</summary>
    public static readonly StyledProperty<double> TickLengthProperty =
        AvaloniaProperty.Register<VerticalProgressBar, double>(nameof(TickLength), 6d);

    /// <summary>刻度线宽。</summary>
    public static readonly StyledProperty<double> TickWidthProperty =
        AvaloniaProperty.Register<VerticalProgressBar, double>(nameof(TickWidth), 1.5d);

    /// <summary>刻度线颜色。</summary>
    public static readonly StyledProperty<IBrush?> TickBrushProperty =
        AvaloniaProperty.Register<VerticalProgressBar, IBrush?>(nameof(TickBrush), IndustrialPalette.Tick);

    /// <summary>刻度数字格式。</summary>
    public static readonly StyledProperty<string?> ScaleLabelFormatProperty =
        AvaloniaProperty.Register<VerticalProgressBar, string?>(nameof(ScaleLabelFormat), "F0");

    /// <summary>刻度数字字号。</summary>
    public static readonly StyledProperty<double> ScaleLabelFontSizeProperty =
        AvaloniaProperty.Register<VerticalProgressBar, double>(nameof(ScaleLabelFontSize), 11d);

    /// <summary>刻度数字颜色。</summary>
    public static readonly StyledProperty<IBrush?> ScaleLabelBrushProperty =
        AvaloniaProperty.Register<VerticalProgressBar, IBrush?>(nameof(ScaleLabelBrush), IndustrialPalette.Label);

    /// <summary>刻度数字字体。</summary>
    public static readonly StyledProperty<FontFamily?> ScaleLabelFontFamilyProperty =
        AvaloniaProperty.Register<VerticalProgressBar, FontFamily?>(nameof(ScaleLabelFontFamily));

    private const double ScaleLabelArea = 38d;
    private const int MaxSegments = 256;
    private const int MaxScaleCount = 64;

    private static readonly LinearGradientBrush ShimmerBandBrush = CreateVerticalGradient(
        Color.FromArgb(0x00, 0xFF, 0xFF, 0xFF),
        Color.FromArgb(0xB4, 0xFF, 0xFF, 0xFF),
        Color.FromArgb(0x00, 0xFF, 0xFF, 0xFF));

    private static readonly LinearGradientBrush CometUpBrush = CreateCometGradient(brightAtTop: true);
    private static readonly LinearGradientBrush CometDownBrush = CreateCometGradient(brightAtTop: false);

    private Rect _barRect;
    private StreamGeometry? _ticksGeometry;
    private Pen? _tickPen;
    private FormattedText[]? _scaleLabels;
    private FormattedText? _valueText;
    private string? _valueTextContent;
    private double _valueTextSize;
    private FontWeight _valueTextWeight;
    private FontFamily? _valueTextFamily;
    private IBrush? _valueTextBrush;
    private double _valueCenterY;
    private string _formattedValue = string.Empty;
    private double _formattedValueNumber = double.NaN;
    private string? _formattedValueFormat;
    private string? _formattedUnit;
    private bool _hasFormattedValue;

    /// <summary>填充方向。</summary>
    public BarDirection Direction
    {
        get => GetValue(DirectionProperty);
        set => SetValue(DirectionProperty, value);
    }

    /// <summary>条体宽度。</summary>
    public double BarWidth
    {
        get => GetValue(BarWidthProperty);
        set => SetValue(BarWidthProperty, value);
    }

    /// <summary>圆角半径。</summary>
    public double CornerRadius
    {
        get => GetValue(CornerRadiusProperty);
        set => SetValue(CornerRadiusProperty, value);
    }

    /// <summary>轨道颜色。</summary>
    public IBrush? TrackBrush
    {
        get => GetValue(TrackBrushProperty);
        set => SetValue(TrackBrushProperty, value);
    }

    /// <summary>填充颜色。</summary>
    public IBrush? ProgressBrush
    {
        get => GetValue(ProgressBrushProperty);
        set => SetValue(ProgressBrushProperty, value);
    }

    /// <summary>是否带柔光。</summary>
    public bool ProgressGlow
    {
        get => GetValue(ProgressGlowProperty);
        set => SetValue(ProgressGlowProperty, value);
    }

    /// <summary>是否启用进度动画。</summary>
    public bool IsAnimated
    {
        get => GetValue(IsAnimatedProperty);
        set => SetValue(IsAnimatedProperty, value);
    }

    /// <summary>进度动画样式。</summary>
    public AnimationStyle AnimationStyle
    {
        get => GetValue(AnimationStyleProperty);
        set => SetValue(AnimationStyleProperty, value);
    }

    /// <summary>动画速度倍率。</summary>
    public double AnimationSpeed
    {
        get => GetValue(AnimationSpeedProperty);
        set => SetValue(AnimationSpeedProperty, value);
    }

    /// <summary>分段数量；0 表示连续填充。</summary>
    public int SegmentCount
    {
        get => GetValue(SegmentCountProperty);
        set => SetValue(SegmentCountProperty, value);
    }

    /// <summary>分段之间的间距。</summary>
    public double SegmentGap
    {
        get => GetValue(SegmentGapProperty);
        set => SetValue(SegmentGapProperty, value);
    }

    /// <summary>是否在顶部显示数值。</summary>
    public bool ShowValueText
    {
        get => GetValue(ShowValueTextProperty);
        set => SetValue(ShowValueTextProperty, value);
    }

    /// <summary>数值格式。</summary>
    public string? ValueFormat
    {
        get => GetValue(ValueFormatProperty);
        set => SetValue(ValueFormatProperty, value);
    }

    /// <summary>数值后缀。</summary>
    public string? Unit
    {
        get => GetValue(UnitProperty);
        set => SetValue(UnitProperty, value);
    }

    /// <summary>数值字号。</summary>
    public double ValueFontSize
    {
        get => GetValue(ValueFontSizeProperty);
        set => SetValue(ValueFontSizeProperty, value);
    }

    /// <summary>数值颜色。</summary>
    public IBrush? ValueBrush
    {
        get => GetValue(ValueBrushProperty);
        set => SetValue(ValueBrushProperty, value);
    }

    /// <summary>数值字体。</summary>
    public FontFamily? ValueFontFamily
    {
        get => GetValue(ValueFontFamilyProperty);
        set => SetValue(ValueFontFamilyProperty, value);
    }

    /// <summary>数值字重。</summary>
    public FontWeight ValueFontWeight
    {
        get => GetValue(ValueFontWeightProperty);
        set => SetValue(ValueFontWeightProperty, value);
    }

    /// <summary>是否显示右侧刻度。</summary>
    public bool ShowScale
    {
        get => GetValue(ShowScaleProperty);
        set => SetValue(ShowScaleProperty, value);
    }

    /// <summary>刻度数量。</summary>
    public int ScaleCount
    {
        get => GetValue(ScaleCountProperty);
        set => SetValue(ScaleCountProperty, value);
    }

    /// <summary>刻度线长度。</summary>
    public double TickLength
    {
        get => GetValue(TickLengthProperty);
        set => SetValue(TickLengthProperty, value);
    }

    /// <summary>刻度线宽。</summary>
    public double TickWidth
    {
        get => GetValue(TickWidthProperty);
        set => SetValue(TickWidthProperty, value);
    }

    /// <summary>刻度线颜色。</summary>
    public IBrush? TickBrush
    {
        get => GetValue(TickBrushProperty);
        set => SetValue(TickBrushProperty, value);
    }

    /// <summary>刻度数字格式。</summary>
    public string? ScaleLabelFormat
    {
        get => GetValue(ScaleLabelFormatProperty);
        set => SetValue(ScaleLabelFormatProperty, value);
    }

    /// <summary>刻度数字字号。</summary>
    public double ScaleLabelFontSize
    {
        get => GetValue(ScaleLabelFontSizeProperty);
        set => SetValue(ScaleLabelFontSizeProperty, value);
    }

    /// <summary>刻度数字颜色。</summary>
    public IBrush? ScaleLabelBrush
    {
        get => GetValue(ScaleLabelBrushProperty);
        set => SetValue(ScaleLabelBrushProperty, value);
    }

    /// <summary>刻度数字字体。</summary>
    public FontFamily? ScaleLabelFontFamily
    {
        get => GetValue(ScaleLabelFontFamilyProperty);
        set => SetValue(ScaleLabelFontFamilyProperty, value);
    }

    /// <inheritdoc />
    protected override Size DefaultSize => new(72, 240);

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == IsAnimatedProperty || change.Property == AnimationStyleProperty)
        {
            SetAnimationActive(IsAnimated && AnimationStyle != AnimationStyle.None);
        }
    }

    /// <inheritdoc />
    protected override void RenderCore(DrawingContext context)
    {
        Size size = Bounds.Size;
        if (size.Width < 8 || size.Height < 16)
        {
            return;
        }

        if (IsStaticCacheInvalid(size))
        {
            RebuildStatic(size);
            MarkStaticCacheBuilt(size);
        }

        double ratio = NormalizedValue;
        double barWidth = _barRect.Width;
        double corner = Math.Clamp(CornerRadius, 0, barWidth / 2);

        if (TrackBrush is not null)
        {
            context.DrawRectangle(TrackBrush, null, _barRect, corner, corner);
        }

        if (ProgressBrush is not null)
        {
            int segments = Math.Clamp(SegmentCount, 0, MaxSegments);
            if (segments > 1)
            {
                DrawSegments(context, segments, ratio, corner);
            }
            else
            {
                DrawContinuous(context, ratio, corner);
            }
        }

        if (ShowScale && _ticksGeometry is not null && _tickPen is not null)
        {
            context.DrawGeometry(null, _tickPen, _ticksGeometry);

            if (_scaleLabels is not null)
            {
                double labelX = _barRect.Right + Math.Max(2, TickLength) + 5;
                for (int i = 0; i < _scaleLabels.Length; i++)
                {
                    if (_scaleLabels[i] is null)
                    {
                        continue;
                    }

                    double ratio2 = _scaleLabels.Length == 1 ? 0 : (double)i / (_scaleLabels.Length - 1);
                    double y = Direction == BarDirection.BottomToTop
                        ? _barRect.Bottom - _barRect.Height * ratio2
                        : _barRect.Top + _barRect.Height * ratio2;
                    context.DrawText(_scaleLabels[i],
                        new Point(labelX, y - _scaleLabels[i].Height / 2));
                }
            }
        }

        if (ShowValueText && ValueBrush is not null && ValueFontSize > 0)
        {
            string content = GetFormattedValue();
            if (_valueText is null
                || !string.Equals(content, _valueTextContent, StringComparison.Ordinal)
                || _valueTextSize != ValueFontSize
                || _valueTextWeight != ValueFontWeight
                || !Equals(_valueTextFamily, ValueFontFamily)
                || !ReferenceEquals(_valueTextBrush, ValueBrush))
            {
                _valueText = DrawHelper.CreateText(content, ValueFontFamily, ValueFontWeight, ValueFontSize, ValueBrush);
                _valueTextContent = content;
                _valueTextSize = ValueFontSize;
                _valueTextWeight = ValueFontWeight;
                _valueTextFamily = ValueFontFamily;
                _valueTextBrush = ValueBrush;
            }

            if (_valueText is not null)
            {
                DrawHelper.DrawTextCentered(context, _valueText, new Point(_barRect.Center.X, _valueCenterY));
            }
        }
    }

    private string GetFormattedValue()
    {
        double value = Value;
        string? format = ValueFormat;
        string? unit = Unit;
        if (!_hasFormattedValue
            || !_formattedValueNumber.Equals(value)
            || !string.Equals(_formattedValueFormat, format, StringComparison.Ordinal)
            || !string.Equals(_formattedUnit, unit, StringComparison.Ordinal))
        {
            _formattedValue = DrawHelper.FormatValue(value, format) + unit;
            _formattedValueNumber = value;
            _formattedValueFormat = format;
            _formattedUnit = unit;
            _hasFormattedValue = true;
        }

        return _formattedValue;
    }

    private void DrawContinuous(DrawingContext context, double ratio, double corner)
    {
        if (ratio <= 0.0005)
        {
            return;
        }

        double height = Math.Max(1, _barRect.Height * ratio);
        double y = Direction == BarDirection.BottomToTop ? _barRect.Bottom - height : _barRect.Top;
        var rect = new Rect(_barRect.X, y, _barRect.Width, height);
        double radius = Math.Min(corner, height / 2);
        double pulse = CurrentPulseOpacity();

        if (ProgressGlow && ratio < 0.995)
        {
            using (context.PushOpacity(0.22 * pulse))
            {
                context.DrawRectangle(ProgressBrush, null, rect.Inflate(2), radius + 2, radius + 2);
            }
        }

        using (context.PushOpacity(pulse))
        {
            context.DrawRectangle(ProgressBrush, null, rect, radius, radius);
        }

        if (IsAnimated && AnimationStyle != AnimationStyle.None && AnimationStyle != AnimationStyle.Pulse)
        {
            DrawAnimatedOverlay(context, rect, radius, rect);
        }
    }

    private void DrawSegments(DrawingContext context, int segments, double ratio, double corner)
    {
        double gap = Math.Max(0, SegmentGap);
        double available = _barRect.Height - gap * (segments - 1);
        if (available <= 0)
        {
            return;
        }

        double segmentHeight = available / segments;
        double radius = Math.Min(corner, segmentHeight / 2);
        double pulse = CurrentPulseOpacity();
        bool animate = IsAnimated && AnimationStyle != AnimationStyle.None && AnimationStyle != AnimationStyle.Pulse;

        for (int i = 0; i < segments; i++)
        {
            // 从填充起点开始数为第 i 段
            double y = Direction == BarDirection.BottomToTop
                ? _barRect.Bottom - (i + 1) * segmentHeight - i * gap
                : _barRect.Top + i * (segmentHeight + gap);

            bool active = ratio * segments > i;

            if (!active)
            {
                break;
            }

            var rect = new Rect(_barRect.X, y, _barRect.Width, segmentHeight);
            using (context.PushOpacity(pulse))
            {
                context.DrawRectangle(ProgressBrush, null, rect, radius, radius);
            }

            if (animate)
            {
                // 以整条轨道为参考，使条纹/流光在分段之间保持连续
                DrawAnimatedOverlay(context, rect, radius, _barRect);
            }
        }
    }

    /// <summary>当前呼吸样式下的填充透明度；其它样式返回 1。</summary>
    private double CurrentPulseOpacity()
    {
        if (!IsAnimated || AnimationStyle != AnimationStyle.Pulse)
        {
            return 1;
        }

        double wave = 0.5 - 0.5 * Math.Cos(AnimationPhase(CurrentAnimationSpeed()) * Math.PI * 2);
        return 0.45 + 0.55 * wave;
    }

    private void DrawAnimatedOverlay(DrawingContext context, Rect clipRect, double clipRadius, Rect patternRect)
    {
        double phase = AnimationPhase(CurrentAnimationSpeed());
        bool upward = Direction == BarDirection.BottomToTop;

        switch (AnimationStyle)
        {
            case AnimationStyle.Stripes:
                double band = Math.Max(6, _barRect.Width * 0.34);
                DrawHelper.DrawMovingStripes(context, new RoundedRect(clipRect, clipRadius), _barRect, phase, band);
                break;

            case AnimationStyle.Shimmer:
                DrawShimmer(context, clipRect, clipRadius, patternRect, phase, upward);
                break;

            case AnimationStyle.Comet:
                DrawComet(context, clipRect, clipRadius, patternRect, phase, upward);
                break;
        }
    }

    private void DrawShimmer(DrawingContext context, Rect clipRect, double clipRadius, Rect patternRect, double phase,
        bool upward)
    {
        double bandHeight = Math.Max(14, patternRect.Height * 0.26);
        double span = patternRect.Height + bandHeight * 2;
        double centerY = upward
            ? patternRect.Bottom + bandHeight - phase * span
            : patternRect.Top - bandHeight + phase * span;
        var band = new Rect(patternRect.X - 2, centerY - bandHeight / 2, patternRect.Width + 4, bandHeight);

        using (context.PushClip(new RoundedRect(clipRect, clipRadius)))
        {
            context.DrawRectangle(ShimmerBandBrush, null, band);
        }
    }

    private void DrawComet(DrawingContext context, Rect clipRect, double clipRadius, Rect patternRect, double phase,
        bool upward)
    {
        double tail = Math.Clamp(patternRect.Height * 0.4, 24, 180);
        double span = patternRect.Height + tail * 2;
        double headY = upward
            ? patternRect.Bottom + tail - phase * span
            : patternRect.Top - tail + phase * span;
        Rect tailRect = upward
            ? new Rect(patternRect.X, headY, patternRect.Width, tail)
            : new Rect(patternRect.X, headY - tail, patternRect.Width, tail);

        using (context.PushClip(new RoundedRect(clipRect, clipRadius)))
        {
            context.DrawRectangle(upward ? CometUpBrush : CometDownBrush, null, tailRect);

            double headRadius = Math.Max(2.5, patternRect.Width * 0.32);
            using (context.PushOpacity(0.75))
            {
                context.DrawEllipse(Brushes.White, null,
                    new Point(patternRect.Center.X, headY), headRadius, headRadius * 0.7);
            }

            context.DrawRectangle(Brushes.White, null,
                new Rect(patternRect.X, headY - 1, patternRect.Width, 2));
        }
    }

    private double CurrentAnimationSpeed()
        => double.IsFinite(AnimationSpeed) ? Math.Clamp(AnimationSpeed, 0.05, 8) : 1;

    private static LinearGradientBrush CreateVerticalGradient(params Color[] colors)
    {
        var brush = new LinearGradientBrush
        {
            StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
            EndPoint = new RelativePoint(0, 1, RelativeUnit.Relative),
        };

        for (int i = 0; i < colors.Length; i++)
        {
            double offset = colors.Length == 1 ? 0 : (double)i / (colors.Length - 1);
            brush.GradientStops.Add(new GradientStop(colors[i], offset));
        }

        return brush;
    }

    private static LinearGradientBrush CreateCometGradient(bool brightAtTop)
    {
        Color bright = Color.FromArgb(0xB4, 0xFF, 0xFF, 0xFF);
        Color transparent = Color.FromArgb(0x00, 0xFF, 0xFF, 0xFF);
        return brightAtTop
            ? CreateVerticalGradient(bright, transparent)
            : CreateVerticalGradient(transparent, bright);
    }

    private void RebuildStatic(Size size)
    {
        double valueArea = ShowValueText ? Math.Max(ValueFontSize * 1.8, 22) : 0;
        double scaleArea = ShowScale ? ScaleLabelArea : 0;
        double usableWidth = Math.Max(4, size.Width - scaleArea);
        double barWidth = Math.Clamp(BarWidth, 4, Math.Max(4, usableWidth - 8));
        double barX = Math.Max(0, (usableWidth - barWidth) / 2);
        double top = valueArea + 2;
        double height = Math.Max(4, size.Height - top - 2);

        _barRect = new Rect(barX, top, barWidth, height);
        _valueCenterY = valueArea / 2;

        _tickPen = TickBrush is null ? null : DrawHelper.CreatePen(TickBrush, Math.Max(0.5, TickWidth), PenLineCap.Round);
        _ticksGeometry = null;
        _scaleLabels = null;

        int scaleCount = Math.Clamp(ScaleCount, 0, MaxScaleCount);
        if (!ShowScale || scaleCount < 2 || ScaleLabelBrush is null || ScaleLabelFontSize <= 0)
        {
            _valueText = null;
            _valueTextContent = null;
            return;
        }

        var geometry = new StreamGeometry();
        var labels = new FormattedText[scaleCount];
        double tickLength = Math.Max(0, TickLength);

        using (StreamGeometryContext tickContext = geometry.Open())
        {
            for (int i = 0; i < scaleCount; i++)
            {
                double ratio = (double)i / (scaleCount - 1);
                double y = Direction == BarDirection.BottomToTop
                    ? _barRect.Bottom - _barRect.Height * ratio
                    : _barRect.Top + _barRect.Height * ratio;

                double x0 = _barRect.Right + 2;
                double x1 = x0 + tickLength;
                tickContext.BeginFigure(new Point(x0, y), false);
                tickContext.LineTo(new Point(x1, y));
                tickContext.EndFigure(false);

                double value = Minimum + (Maximum - Minimum) * ratio;
                FormattedText? label = DrawHelper.CreateText(
                    DrawHelper.FormatValue(value, ScaleLabelFormat),
                    ScaleLabelFontFamily,
                    FontWeight.Normal,
                    ScaleLabelFontSize,
                    ScaleLabelBrush);

                if (label is not null)
                {
                    labels[i] = label;
                }
            }
        }

        _ticksGeometry = geometry;
        _scaleLabels = labels;
        _valueText = null;
        _valueTextContent = null;
    }
}
