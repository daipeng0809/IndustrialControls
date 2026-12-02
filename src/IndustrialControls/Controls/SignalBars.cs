using Avalonia;
using Avalonia.Media;
using IndustrialControls.Primitives;

namespace IndustrialControls.Controls;

/// <summary>
/// 信号柱：一排上下跳动的柱形指示，可用于信号强度、音频电平、数据活跃度等场景。
/// </summary>
/// <example>
/// <code>
/// &lt;ic:SignalBars Width="160" Height="48" IsAnimated="True" BarCount="9" /&gt;
/// </code>
/// </example>
public class SignalBars : AnimatedControl
{
    /// <summary>是否播放跳动动画。</summary>
    public static readonly StyledProperty<bool> IsAnimatedProperty =
        AvaloniaProperty.Register<SignalBars, bool>(nameof(IsAnimated));

    /// <summary>柱子数量。</summary>
    public static readonly StyledProperty<int> BarCountProperty =
        AvaloniaProperty.Register<SignalBars, int>(nameof(BarCount), 7);

    /// <summary>柱子间距（像素）。</summary>
    public static readonly StyledProperty<double> BarGapProperty =
        AvaloniaProperty.Register<SignalBars, double>(nameof(BarGap), 4d);

    /// <summary>柱子圆角半径。</summary>
    public static readonly StyledProperty<double> CornerRadiusProperty =
        AvaloniaProperty.Register<SignalBars, double>(nameof(CornerRadius), 3d);

    /// <summary>柱子的最小高度比例（0~1）。</summary>
    public static readonly StyledProperty<double> MinBarRatioProperty =
        AvaloniaProperty.Register<SignalBars, double>(nameof(MinBarRatio), 0.18d);

    /// <summary>动画速度倍率（1 表示每秒完成一个循环）。</summary>
    public static readonly StyledProperty<double> AnimationSpeedProperty =
        AvaloniaProperty.Register<SignalBars, double>(nameof(AnimationSpeed), 0.8d);

    /// <summary>柱子颜色。</summary>
    public static readonly StyledProperty<IBrush?> BarBrushProperty =
        AvaloniaProperty.Register<SignalBars, IBrush?>(nameof(BarBrush), IndustrialPalette.Accent);

    /// <summary>轨道颜色（柱子的背景）。</summary>
    public static readonly StyledProperty<IBrush?> TrackBrushProperty =
        AvaloniaProperty.Register<SignalBars, IBrush?>(nameof(TrackBrush), IndustrialPalette.Track);

    /// <summary>是否绘制轨道背景。</summary>
    public static readonly StyledProperty<bool> ShowTrackProperty =
        AvaloniaProperty.Register<SignalBars, bool>(nameof(ShowTrack), true);

    private const int MaxBars = 64;

    /// <summary>是否播放跳动动画。</summary>
    public bool IsAnimated
    {
        get => GetValue(IsAnimatedProperty);
        set => SetValue(IsAnimatedProperty, value);
    }

    /// <summary>柱子数量。</summary>
    public int BarCount
    {
        get => GetValue(BarCountProperty);
        set => SetValue(BarCountProperty, value);
    }

    /// <summary>柱子间距。</summary>
    public double BarGap
    {
        get => GetValue(BarGapProperty);
        set => SetValue(BarGapProperty, value);
    }

    /// <summary>柱子圆角半径。</summary>
    public double CornerRadius
    {
        get => GetValue(CornerRadiusProperty);
        set => SetValue(CornerRadiusProperty, value);
    }

    /// <summary>柱子的最小高度比例。</summary>
    public double MinBarRatio
    {
        get => GetValue(MinBarRatioProperty);
        set => SetValue(MinBarRatioProperty, value);
    }

    /// <summary>动画速度倍率。</summary>
    public double AnimationSpeed
    {
        get => GetValue(AnimationSpeedProperty);
        set => SetValue(AnimationSpeedProperty, value);
    }

    /// <summary>柱子颜色。</summary>
    public IBrush? BarBrush
    {
        get => GetValue(BarBrushProperty);
        set => SetValue(BarBrushProperty, value);
    }

    /// <summary>轨道颜色。</summary>
    public IBrush? TrackBrush
    {
        get => GetValue(TrackBrushProperty);
        set => SetValue(TrackBrushProperty, value);
    }

    /// <summary>是否绘制轨道背景。</summary>
    public bool ShowTrack
    {
        get => GetValue(ShowTrackProperty);
        set => SetValue(ShowTrackProperty, value);
    }

    /// <inheritdoc />
    protected override Size MeasureOverride(Size availableSize)
    {
        double width = double.IsInfinity(availableSize.Width) ? 160 : availableSize.Width;
        double height = double.IsInfinity(availableSize.Height) ? 48 : availableSize.Height;
        return new Size(width, height);
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == IsAnimatedProperty)
        {
            SetAnimationActive(IsAnimated);
        }

        InvalidateVisual();
    }

    /// <inheritdoc />
    public override void Render(DrawingContext context)
    {
        Size size = Bounds.Size;
        if (size.Width < 4 || size.Height < 8)
        {
            return;
        }

        int count = Math.Clamp(BarCount, 1, MaxBars);
        double gap = double.IsFinite(BarGap) ? Math.Max(0, BarGap) : 4;
        double barWidth = (size.Width - gap * (count - 1)) / count;
        if (barWidth <= 0.5)
        {
            gap = 0;
            barWidth = size.Width / count;
        }

        if (barWidth < 0.5)
        {
            return;
        }

        double corner = double.IsFinite(CornerRadius)
            ? Math.Clamp(CornerRadius, 0, Math.Min(barWidth / 2, size.Height / 2))
            : 0;
        double minRatio = double.IsFinite(MinBarRatio) ? Math.Clamp(MinBarRatio, 0, 1) : 0.18;
        double speed = double.IsFinite(AnimationSpeed) ? Math.Clamp(AnimationSpeed, 0, 8) : 0.8;
        double timeline = AnimationTime * speed;

        for (int i = 0; i < count; i++)
        {
            double x = i * (barWidth + gap);
            if (ShowTrack && TrackBrush is not null)
            {
                context.DrawRectangle(TrackBrush, null, new Rect(x, 0, barWidth, size.Height), corner, corner);
            }

            // 两个不同频率的正弦叠加，让柱高变化更自然
            double phase = timeline + i * 0.16;
            double primary = 0.5 + 0.5 * Math.Sin(phase * Math.PI * 2);
            double secondary = 0.5 + 0.5 * Math.Sin((timeline * 1.7 + i * 0.37) * Math.PI * 2);
            double level = minRatio + (1 - minRatio) * (primary * 0.65 + secondary * 0.35);
            double height = Math.Max(2, size.Height * level);

            if (BarBrush is not null)
            {
                context.DrawRectangle(BarBrush, null,
                    new Rect(x, size.Height - height, barWidth, height), corner, corner);
            }
        }
    }
}
