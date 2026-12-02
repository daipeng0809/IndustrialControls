using Avalonia;
using Avalonia.Media;
using IndustrialControls.Primitives;

namespace IndustrialControls.Controls;

/// <summary>
/// 旋转加载环：用于“正在加载/等待/通讯中”等状态，支持弧形拖尾、彗星与虚线三种旋转样式。
/// </summary>
/// <example>
/// <code>
/// &lt;ic:LoadingRing Width="36" Height="36" IsSpinning="True" SpinStyle="Comet" /&gt;
/// </code>
/// </example>
public class LoadingRing : AnimatedControl
{
    /// <summary>是否旋转。</summary>
    public static readonly StyledProperty<bool> IsSpinningProperty =
        AvaloniaProperty.Register<LoadingRing, bool>(nameof(IsSpinning));

    /// <summary>旋转样式。</summary>
    public static readonly StyledProperty<SpinStyle> SpinStyleProperty =
        AvaloniaProperty.Register<LoadingRing, SpinStyle>(nameof(SpinStyle), SpinStyle.Arc);

    /// <summary>转速（圈/秒）。</summary>
    public static readonly StyledProperty<double> SpinSpeedProperty =
        AvaloniaProperty.Register<LoadingRing, double>(nameof(SpinSpeed), 0.9d);

    /// <summary>圆环粗度。</summary>
    public static readonly StyledProperty<double> ThicknessProperty =
        AvaloniaProperty.Register<LoadingRing, double>(nameof(Thickness), 6d);

    /// <summary>圆环颜色。</summary>
    public static readonly StyledProperty<IBrush?> RingBrushProperty =
        AvaloniaProperty.Register<LoadingRing, IBrush?>(nameof(RingBrush), IndustrialPalette.Accent);

    /// <summary>轨道颜色。</summary>
    public static readonly StyledProperty<IBrush?> TrackBrushProperty =
        AvaloniaProperty.Register<LoadingRing, IBrush?>(nameof(TrackBrush), IndustrialPalette.Track);

    /// <summary>是否显示轨道圆环。</summary>
    public static readonly StyledProperty<bool> ShowTrackProperty =
        AvaloniaProperty.Register<LoadingRing, bool>(nameof(ShowTrack), true);

    /// <summary>端点是否圆角。</summary>
    public static readonly StyledProperty<bool> RoundCapsProperty =
        AvaloniaProperty.Register<LoadingRing, bool>(nameof(RoundCaps), true);

    private const int MaxLayers = 10;

    private readonly MutableArc[] _arcs = new MutableArc[MaxLayers];

    private Pen? _ringPen;
    private Pen? _trackPen;
    private double _penThickness = double.NaN;
    private bool _pensDirty = true;

    public LoadingRing()
    {
        for (int i = 0; i < _arcs.Length; i++)
        {
            _arcs[i] = new MutableArc(1);
        }
    }

    /// <summary>是否旋转。</summary>
    public bool IsSpinning
    {
        get => GetValue(IsSpinningProperty);
        set => SetValue(IsSpinningProperty, value);
    }

    /// <summary>旋转样式。</summary>
    public SpinStyle SpinStyle
    {
        get => GetValue(SpinStyleProperty);
        set => SetValue(SpinStyleProperty, value);
    }

    /// <summary>转速（圈/秒）。</summary>
    public double SpinSpeed
    {
        get => GetValue(SpinSpeedProperty);
        set => SetValue(SpinSpeedProperty, value);
    }

    /// <summary>圆环粗度。</summary>
    public double Thickness
    {
        get => GetValue(ThicknessProperty);
        set => SetValue(ThicknessProperty, value);
    }

    /// <summary>圆环颜色。</summary>
    public IBrush? RingBrush
    {
        get => GetValue(RingBrushProperty);
        set => SetValue(RingBrushProperty, value);
    }

    /// <summary>轨道颜色。</summary>
    public IBrush? TrackBrush
    {
        get => GetValue(TrackBrushProperty);
        set => SetValue(TrackBrushProperty, value);
    }

    /// <summary>是否显示轨道圆环。</summary>
    public bool ShowTrack
    {
        get => GetValue(ShowTrackProperty);
        set => SetValue(ShowTrackProperty, value);
    }

    /// <summary>端点是否圆角。</summary>
    public bool RoundCaps
    {
        get => GetValue(RoundCapsProperty);
        set => SetValue(RoundCapsProperty, value);
    }

    /// <inheritdoc />
    protected override Size MeasureOverride(Size availableSize)
    {
        double width = double.IsInfinity(availableSize.Width) ? 40 : availableSize.Width;
        double height = double.IsInfinity(availableSize.Height) ? 40 : availableSize.Height;
        return new Size(width, height);
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == IsSpinningProperty)
        {
            SetAnimationActive(IsSpinning);
        }

        if (change.Property == RingBrushProperty
            || change.Property == TrackBrushProperty
            || change.Property == ThicknessProperty
            || change.Property == RoundCapsProperty)
        {
            _pensDirty = true;
        }

        InvalidateVisual();
    }

    /// <inheritdoc />
    public override void Render(DrawingContext context)
    {
        Size size = Bounds.Size;
        if (size.Width < 8 || size.Height < 8)
        {
            return;
        }

        double maxThickness = Math.Max(1, Math.Min(size.Width, size.Height) / 3);
        double thickness = double.IsFinite(Thickness) ? Math.Clamp(Thickness, 1, maxThickness) : 6;
        double radius = Math.Min(size.Width, size.Height) / 2 - thickness / 2 - 2;
        if (radius <= 1)
        {
            return;
        }

        EnsurePens(thickness);
        var center = new Point(size.Width / 2, size.Height / 2);

        if (ShowTrack && _trackPen is not null)
        {
            context.DrawEllipse(null, _trackPen, center, radius, radius);
        }

        if (_ringPen is null)
        {
            return;
        }

        double phase = AnimationPhase(CurrentSpeed());
        double headAngle = -90 + phase * 360;

        switch (SpinStyle)
        {
            case SpinStyle.Comet:
                DrawTail(context, center, radius, headAngle, 150, 8, 0.9, drawHead: true, thickness);
                break;

            case SpinStyle.Dashes:
                DrawDashes(context, center, radius, phase);
                break;

            default:
                DrawTail(context, center, radius, headAngle, 280, MaxLayers, 0.95, drawHead: false, thickness);
                break;
        }
    }

    /// <summary>绘制由多段圆弧组成的渐隐拖尾。</summary>
    private void DrawTail(DrawingContext context, Point center, double radius, double headAngle, double tailSweep,
        int layers, double maxOpacity, bool drawHead, double thickness)
    {
        if (_ringPen is null)
        {
            return;
        }

        double step = tailSweep / layers;

        // 从尾部画到头部，保证头部位于最上层
        for (int i = layers - 1; i >= 0; i--)
        {
            double endAngle = headAngle - i * step;
            _arcs[i].Update(center, radius, endAngle - step, step);

            double opacity = maxOpacity * Math.Pow(1 - (double)i / layers, 1.3);
            if (opacity < 0.02)
            {
                continue;
            }

            using (context.PushOpacity(opacity))
            {
                context.DrawGeometry(null, _ringPen, _arcs[i].Geometry);
            }
        }

        if (!drawHead)
        {
            return;
        }

        Point head = DrawHelper.PolarPoint(center, radius, headAngle);
        double headRadius = Math.Max(1.5, thickness * 0.55);
        using (context.PushOpacity(0.9))
        {
            context.DrawEllipse(Brushes.White, null, head, headRadius, headRadius);
        }

        using (context.PushOpacity(0.22))
        {
            context.DrawEllipse(Brushes.White, null, head, headRadius * 2.1, headRadius * 2.1);
        }
    }

    /// <summary>绘制沿圆周均匀分布并旋转的点划。</summary>
    private void DrawDashes(DrawingContext context, Point center, double radius, double phase)
    {
        if (_ringPen is null)
        {
            return;
        }

        const int count = MaxLayers;
        const double step = 360.0 / count;
        const double dashSweep = 20.0;
        double rotation = phase * 360;

        for (int i = 0; i < count; i++)
        {
            _arcs[i].Update(center, radius, -90 + rotation + i * step, dashSweep);
            using (context.PushOpacity(0.85))
            {
                context.DrawGeometry(null, _ringPen, _arcs[i].Geometry);
            }
        }
    }

    private void EnsurePens(double thickness)
    {
        if (!_pensDirty && _penThickness.Equals(thickness))
        {
            return;
        }

        PenLineCap cap = RoundCaps ? PenLineCap.Round : PenLineCap.Flat;
        _ringPen = RingBrush is null ? null : DrawHelper.CreatePen(RingBrush, thickness, cap);
        _trackPen = TrackBrush is null ? null : DrawHelper.CreatePen(TrackBrush, thickness, cap);
        _penThickness = thickness;
        _pensDirty = false;
    }

    private double CurrentSpeed()
        => double.IsFinite(SpinSpeed) ? Math.Clamp(SpinSpeed, 0.05, 8) : 0.9;
}
