using Avalonia;
using Avalonia.Media;
using IndustrialControls.Primitives;

namespace IndustrialControls.Controls;

/// <summary>
/// 扇形进度条：环形/扇形进度弧 + 中心数值文字，支持渐变画刷、圆角端点与柔光。
/// </summary>
/// <remarks>角度约定与 <see cref="Gauge"/> 相同：0° 指向 3 点钟方向，顺时针为正。默认从 135° 扫过 270°（开口向下）。</remarks>
public class SectorProgressBar : InstrumentBase
{
    /// <summary>起始角度（度）。</summary>
    public static readonly StyledProperty<double> StartAngleProperty =
        AvaloniaProperty.Register<SectorProgressBar, double>(nameof(StartAngle), 135d);

    /// <summary>扫过角度（度）。</summary>
    public static readonly StyledProperty<double> SweepAngleProperty =
        AvaloniaProperty.Register<SectorProgressBar, double>(nameof(SweepAngle), 270d);

    /// <summary>进度弧粗度。</summary>
    public static readonly StyledProperty<double> ThicknessProperty =
        AvaloniaProperty.Register<SectorProgressBar, double>(nameof(Thickness), 14d);

    /// <summary>轨道颜色。</summary>
    public static readonly StyledProperty<IBrush?> TrackBrushProperty =
        AvaloniaProperty.Register<SectorProgressBar, IBrush?>(nameof(TrackBrush), IndustrialPalette.Track);

    /// <summary>进度弧颜色，可使用渐变。</summary>
    public static readonly StyledProperty<IBrush?> ProgressBrushProperty =
        AvaloniaProperty.Register<SectorProgressBar, IBrush?>(nameof(ProgressBrush), IndustrialPalette.Accent);

    /// <summary>是否带柔光。</summary>
    public static readonly StyledProperty<bool> ProgressGlowProperty =
        AvaloniaProperty.Register<SectorProgressBar, bool>(nameof(ProgressGlow), true);

    /// <summary>进度弧端点是否为圆角。</summary>
    public static readonly StyledProperty<bool> RoundCapsProperty =
        AvaloniaProperty.Register<SectorProgressBar, bool>(nameof(RoundCaps), true);

    /// <summary>是否启用进度动画。</summary>
    public static readonly StyledProperty<bool> IsAnimatedProperty =
        AvaloniaProperty.Register<SectorProgressBar, bool>(nameof(IsAnimated));

    /// <summary>进度动画样式。</summary>
    public static readonly StyledProperty<AnimationStyle> AnimationStyleProperty =
        AvaloniaProperty.Register<SectorProgressBar, AnimationStyle>(nameof(AnimationStyle), AnimationStyle.Stripes);

    /// <summary>动画速度倍率（1 表示每秒完成一个循环）。</summary>
    public static readonly StyledProperty<double> AnimationSpeedProperty =
        AvaloniaProperty.Register<SectorProgressBar, double>(nameof(AnimationSpeed), 1d);

    /// <summary>是否显示中心数值。</summary>
    public static readonly StyledProperty<bool> ShowValueTextProperty =
        AvaloniaProperty.Register<SectorProgressBar, bool>(nameof(ShowValueText), true);

    /// <summary>数值格式，默认 "F0"。</summary>
    public static readonly StyledProperty<string?> ValueFormatProperty =
        AvaloniaProperty.Register<SectorProgressBar, string?>(nameof(ValueFormat), "F0");

    /// <summary>数值字号。</summary>
    public static readonly StyledProperty<double> ValueFontSizeProperty =
        AvaloniaProperty.Register<SectorProgressBar, double>(nameof(ValueFontSize), 30d);

    /// <summary>数值颜色。</summary>
    public static readonly StyledProperty<IBrush?> ValueBrushProperty =
        AvaloniaProperty.Register<SectorProgressBar, IBrush?>(nameof(ValueBrush), IndustrialPalette.Text);

    /// <summary>数值字体。</summary>
    public static readonly StyledProperty<FontFamily?> ValueFontFamilyProperty =
        AvaloniaProperty.Register<SectorProgressBar, FontFamily?>(nameof(ValueFontFamily));

    /// <summary>数值字重。</summary>
    public static readonly StyledProperty<FontWeight> ValueFontWeightProperty =
        AvaloniaProperty.Register<SectorProgressBar, FontWeight>(nameof(ValueFontWeight), FontWeight.Bold);

    /// <summary>数值相对圆心偏移（像素）。</summary>
    public static readonly StyledProperty<Point> ValueOffsetProperty =
        AvaloniaProperty.Register<SectorProgressBar, Point>(nameof(ValueOffset), new Point(0, -4));

    /// <summary>说明文字（可为空）。</summary>
    public static readonly StyledProperty<string?> LabelProperty =
        AvaloniaProperty.Register<SectorProgressBar, string?>(nameof(Label));

    /// <summary>说明文字字号。</summary>
    public static readonly StyledProperty<double> LabelFontSizeProperty =
        AvaloniaProperty.Register<SectorProgressBar, double>(nameof(LabelFontSize), 12d);

    /// <summary>说明文字颜色。</summary>
    public static readonly StyledProperty<IBrush?> LabelBrushProperty =
        AvaloniaProperty.Register<SectorProgressBar, IBrush?>(nameof(LabelBrush), IndustrialPalette.Muted);

    /// <summary>说明文字字体。</summary>
    public static readonly StyledProperty<FontFamily?> LabelFontFamilyProperty =
        AvaloniaProperty.Register<SectorProgressBar, FontFamily?>(nameof(LabelFontFamily));

    /// <summary>说明文字相对圆心偏移（像素）。</summary>
    public static readonly StyledProperty<Point> LabelOffsetProperty =
        AvaloniaProperty.Register<SectorProgressBar, Point>(nameof(LabelOffset), new Point(0, 28));

    private Point _center;
    private double _radius;
    private StreamGeometry? _trackGeometry;
    private MutableArc? _progressArc;
    private Pen? _trackPen;
    private Pen? _progressPen;
    private Pen? _glowPen;
    private Pen? _stripePen;
    private Pen? _trailPen;
    private MutableArc[]? _trailArcs;
    private MutableArc[]? _stripeArcs;
    private double _stripeDashLength;
    private double _stripePeriod;
    private FormattedText? _labelText;
    private FormattedText? _valueText;
    private string? _valueTextContent;
    private double _valueTextSize;
    private FontWeight _valueTextWeight;
    private FontFamily? _valueTextFamily;
    private IBrush? _valueTextBrush;
    private string _formattedValue = string.Empty;
    private double _formattedValueNumber = double.NaN;
    private string? _formattedValueFormat;
    private bool _hasFormattedValue;

    /// <summary>起始角度（度）。</summary>
    public double StartAngle
    {
        get => GetValue(StartAngleProperty);
        set => SetValue(StartAngleProperty, value);
    }

    /// <summary>扫过角度（度）。</summary>
    public double SweepAngle
    {
        get => GetValue(SweepAngleProperty);
        set => SetValue(SweepAngleProperty, value);
    }

    /// <summary>进度弧粗度。</summary>
    public double Thickness
    {
        get => GetValue(ThicknessProperty);
        set => SetValue(ThicknessProperty, value);
    }

    /// <summary>轨道颜色。</summary>
    public IBrush? TrackBrush
    {
        get => GetValue(TrackBrushProperty);
        set => SetValue(TrackBrushProperty, value);
    }

    /// <summary>进度弧颜色。</summary>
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

    /// <summary>进度弧端点是否为圆角。</summary>
    public bool RoundCaps
    {
        get => GetValue(RoundCapsProperty);
        set => SetValue(RoundCapsProperty, value);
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

    /// <summary>是否显示中心数值。</summary>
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

    /// <summary>数值相对圆心偏移（像素）。</summary>
    public Point ValueOffset
    {
        get => GetValue(ValueOffsetProperty);
        set => SetValue(ValueOffsetProperty, value);
    }

    /// <summary>说明文字。</summary>
    public string? Label
    {
        get => GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }

    /// <summary>说明文字字号。</summary>
    public double LabelFontSize
    {
        get => GetValue(LabelFontSizeProperty);
        set => SetValue(LabelFontSizeProperty, value);
    }

    /// <summary>说明文字颜色。</summary>
    public IBrush? LabelBrush
    {
        get => GetValue(LabelBrushProperty);
        set => SetValue(LabelBrushProperty, value);
    }

    /// <summary>说明文字字体。</summary>
    public FontFamily? LabelFontFamily
    {
        get => GetValue(LabelFontFamilyProperty);
        set => SetValue(LabelFontFamilyProperty, value);
    }

    /// <summary>说明文字相对圆心偏移（像素）。</summary>
    public Point LabelOffset
    {
        get => GetValue(LabelOffsetProperty);
        set => SetValue(LabelOffsetProperty, value);
    }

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
        if (size.Width < 8 || size.Height < 8)
        {
            return;
        }

        if (IsStaticCacheInvalid(size))
        {
            RebuildStatic(size);
            MarkStaticCacheBuilt(size);
        }

        bool fullCircle = DrawHelper.IsFullCircle(SweepAngle);
        double normalized = NormalizedValue;

        if (_trackPen is not null)
        {
            if (fullCircle)
            {
                context.DrawEllipse(null, _trackPen, _center, _radius, _radius);
            }
            else if (_trackGeometry is not null)
            {
                context.DrawGeometry(null, _trackPen, _trackGeometry);
            }
        }

        if (normalized > 0.0005 && _progressPen is not null)
        {
            double pulse = CurrentPulseOpacity();
            using (context.PushOpacity(pulse))
            {
                if (fullCircle && normalized >= 0.9995)
                {
                    context.DrawEllipse(null, _progressPen, _center, _radius, _radius);
                }
                else if (_progressArc is not null)
                {
                    // 复用同一个几何对象，每帧只更新端点，避免分配
                    _progressArc.Update(_center, _radius, StartAngle, SweepAngle * normalized);
                    PathGeometry progress = _progressArc.Geometry;

                    if (ProgressGlow && _glowPen is not null)
                    {
                        using (context.PushOpacity(0.18))
                        {
                            context.DrawGeometry(null, _glowPen, progress);
                        }
                    }

                    context.DrawGeometry(null, _progressPen, progress);
                }
            }

            if (IsAnimated && AnimationStyle != AnimationStyle.None && AnimationStyle != AnimationStyle.Pulse)
            {
                DrawAnimatedOverlay(context, Math.Clamp(SweepAngle * normalized, -360, 360));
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
                DrawHelper.DrawTextCentered(context, _valueText, _center + ValueOffset);
            }
        }

        if (_labelText is not null)
        {
            DrawHelper.DrawTextCentered(context, _labelText, _center + LabelOffset);
        }
    }

    /// <summary>当前呼吸样式下的进度弧透明度；其它样式返回 1。</summary>
    private double CurrentPulseOpacity()
    {
        if (!IsAnimated || AnimationStyle != AnimationStyle.Pulse)
        {
            return 1;
        }

        double wave = 0.5 - 0.5 * Math.Cos(AnimationPhase(CurrentAnimationSpeed()) * Math.PI * 2);
        return 0.45 + 0.55 * wave;
    }

    private void DrawAnimatedOverlay(DrawingContext context, double sweep)
    {
        if (!double.IsFinite(sweep) || Math.Abs(sweep) < 4)
        {
            return;
        }

        double phase = AnimationPhase(CurrentAnimationSpeed());
        switch (AnimationStyle)
        {
            case AnimationStyle.Stripes:
                DrawArcStripes(context, sweep, phase);
                break;

            case AnimationStyle.Shimmer:
                DrawArcTrail(context, sweep, phase, comet: false);
                break;

            case AnimationStyle.Comet:
                DrawArcTrail(context, sweep, phase, comet: true);
                break;
        }
    }

    /// <summary>沿进度弧绘制流动的短划，形成“条纹”效果。</summary>
    private void DrawArcStripes(DrawingContext context, double sweep, double phase)
    {
        if (_stripePen is null || _stripePeriod <= 0)
        {
            return;
        }

        double sign = sweep >= 0 ? 1 : -1;
        double arcLength = _radius * Math.Abs(sweep) * Math.PI / 180;
        if (arcLength < 2)
        {
            return;
        }

        MutableArc[] stripeArcs = GetStripeArcs();
        double dash = _stripeDashLength;
        double offset = phase * _stripePeriod;
        double degreesPerPixel = 180 / (Math.PI * _radius);

        using (context.PushOpacity(0.3))
        {
            int index = 0;
            for (double start = -dash + offset;
                 start < arcLength && index < stripeArcs.Length;
                 start += _stripePeriod)
            {
                double a0 = Math.Max(0, start);
                double a1 = Math.Min(arcLength, start + dash);
                if (a1 - a0 < 0.4)
                {
                    continue;
                }

                double angle0 = StartAngle + sign * a0 * degreesPerPixel;
                double angle1 = StartAngle + sign * a1 * degreesPerPixel;
                stripeArcs[index].Update(_center, _radius, angle0, angle1 - angle0);
                context.DrawGeometry(null, _stripePen, stripeArcs[index].Geometry);
                index++;
            }
        }
    }

    /// <summary>按需创建条纹弧段池，未使用 Stripes 样式的控件不产生这部分开销。</summary>
    private MutableArc[] GetStripeArcs()
    {
        if (_stripeArcs is not null)
        {
            return _stripeArcs;
        }

        double fullCircleLength = Math.PI * 2 * _radius;
        int count = (int)Math.Ceiling((fullCircleLength + _stripeDashLength * 2) / _stripePeriod) + 1;
        _stripeArcs = CreateArcPool(Math.Clamp(count, 1, 384));
        return _stripeArcs;
    }

    private string GetFormattedValue()
    {
        double value = Value;
        string? format = ValueFormat;
        if (!_hasFormattedValue
            || !_formattedValueNumber.Equals(value)
            || !string.Equals(_formattedValueFormat, format, StringComparison.Ordinal))
        {
            _formattedValue = DrawHelper.FormatValue(value, format);
            _formattedValueNumber = value;
            _formattedValueFormat = format;
            _hasFormattedValue = true;
        }

        return _formattedValue;
    }

    /// <summary>沿进度弧绘制带拖尾的高光：<paramref name="comet"/> 为 true 时带高亮头部。</summary>
    private void DrawArcTrail(DrawingContext context, double sweep, double phase, bool comet)
    {
        if (_trailPen is null)
        {
            return;
        }

        double sign = sweep >= 0 ? 1 : -1;
        double arcLength = _radius * Math.Abs(sweep) * Math.PI / 180;
        if (arcLength < 3)
        {
            return;
        }

        MutableArc[] trailArcs = GetTrailArcs();
        int layers = comet ? 8 : 5;
        double tail = comet
            ? Math.Max(Thickness * 2.4, arcLength * 0.3)
            : Math.Max(Thickness * 2.2, arcLength * 0.16);
        tail = Math.Min(tail, arcLength);
        double layerLength = tail / layers;
        double head = -tail + phase * (arcLength + tail * 2);
        double degreesPerPixel = 180 / (Math.PI * _radius);
        double headOpacity = comet ? 0.62 : 0.45;

        // 从尾部画到头部，保证高亮头部位于拖尾之上
        for (int i = layers - 1; i >= 0; i--)
        {
            double end = head - i * layerLength;
            double start = end - layerLength;
            double a0 = Math.Max(0, start);
            double a1 = Math.Min(arcLength, end);
            if (a1 - a0 < 0.4)
            {
                continue;
            }

            double angle0 = StartAngle + sign * a0 * degreesPerPixel;
            double angle1 = StartAngle + sign * a1 * degreesPerPixel;
            trailArcs[i].Update(_center, _radius, angle0, angle1 - angle0);

            double opacity = headOpacity * (1 - (double)i / layers);
            using (context.PushOpacity(opacity))
            {
                context.DrawGeometry(null, _trailPen, trailArcs[i].Geometry);
            }
        }

        if (comet && head >= 0 && head <= arcLength)
        {
            Point headPoint = DrawHelper.PolarPoint(_center, _radius, StartAngle + sign * head * degreesPerPixel);
            double headRadius = Math.Max(2, Thickness * 0.28);
            using (context.PushOpacity(0.85))
            {
                context.DrawEllipse(Brushes.White, null, headPoint, headRadius, headRadius);
            }

            using (context.PushOpacity(0.22))
            {
                context.DrawEllipse(Brushes.White, null, headPoint, headRadius * 2.2, headRadius * 2.2);
            }
        }
    }

    /// <summary>按需创建流光拖尾的弧段池，未使用 Shimmer/Comet 样式的控件不产生这部分开销。</summary>
    private MutableArc[] GetTrailArcs() => _trailArcs ??= CreateArcPool(10);

    private MutableArc[] CreateArcPool(int count)
    {
        var arcs = new MutableArc[count];
        for (int i = 0; i < arcs.Length; i++)
        {
            arcs[i] = new MutableArc(_radius);
        }

        return arcs;
    }

    private double CurrentAnimationSpeed()
        => double.IsFinite(AnimationSpeed) ? Math.Clamp(AnimationSpeed, 0.05, 8) : 1;

    private void RebuildStatic(Size size)
    {
        double thickness = double.IsFinite(Thickness) ? Math.Max(0.5, Thickness) : 14;
        _center = new Point(size.Width / 2, size.Height / 2);
        _radius = Math.Max(1, Math.Min(size.Width, size.Height) / 2 - 2 - thickness / 2);

        PenLineCap cap = RoundCaps ? PenLineCap.Round : PenLineCap.Flat;
        _trackPen = TrackBrush is null ? null : DrawHelper.CreatePen(TrackBrush, thickness, cap);
        _progressPen = ProgressBrush is null ? null : DrawHelper.CreatePen(ProgressBrush, thickness, cap);
        _glowPen = ProgressBrush is null
            ? null
            : DrawHelper.CreatePen(ProgressBrush, thickness + Math.Max(6, thickness * 0.9), PenLineCap.Round);
        _stripePen = ProgressBrush is null
            ? null
            : DrawHelper.CreatePen(Brushes.White, thickness, PenLineCap.Flat);
        _trailPen = ProgressBrush is null
            ? null
            : DrawHelper.CreatePen(Brushes.White, thickness, PenLineCap.Round);

        _progressArc = new MutableArc(_radius);
        _trailArcs = null;
        _stripeArcs = null;
        _stripeDashLength = 0;
        _stripePeriod = 0;
        if (ProgressBrush is not null)
        {
            double dash = Math.Max(4, thickness * 0.85);
            _stripeDashLength = dash;
            _stripePeriod = dash * 1.9;
        }

        _trackGeometry = DrawHelper.IsFullCircle(SweepAngle)
            ? null
            : DrawHelper.CreateArc(_center, _radius, StartAngle, SweepAngle);

        _labelText = DrawHelper.CreateText(Label, LabelFontFamily, FontWeight.Normal, LabelFontSize, LabelBrush);
        _valueText = null;
        _valueTextContent = null;
    }
}
