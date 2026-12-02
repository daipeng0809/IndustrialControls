using Avalonia;
using Avalonia.Controls;
using IndustrialControls.Primitives;

namespace IndustrialControls.Controls;

/// <summary>
/// 带帧动画支持的自绘控件基类。
/// </summary>
/// <remarks>
/// <para>
/// 派生类通过 <see cref="SetAnimationActive"/> 打开/关闭动画帧；控件移出可视树或变为不可见时会自动停止，
/// 重新可见后按最后一次请求恢复，因此不会在后台空转。
/// </para>
/// <para>
/// 动画帧率约 60 FPS，派生类应在 <see cref="OnAnimationTick"/> 中只更新相位等轻量状态，
/// 并把实际绘制放在 <c>Render</c> 中。
/// </para>
/// </remarks>
public abstract class AnimatedControl : Control
{
    private readonly AnimationDriver _driver;
    private bool _wantsAnimation;
    private bool _isAttached;

    protected AnimatedControl()
    {
        _driver = new AnimationDriver(this, OnFrame);
    }

    /// <summary>动画累计运行时间（秒）。停止动画时归零。</summary>
    protected double AnimationTime { get; private set; }

    /// <summary>动画帧是否正在运行（已附加到可视树、实际可见且开关打开）。</summary>
    protected bool IsAnimationRunning => _driver.IsRunning;

    static AnimatedControl()
    {
        FocusableProperty.OverrideDefaultValue<AnimatedControl>(false);
    }

    /// <summary>
    /// 请求开启或停止动画帧。控件不在可视树中或不可见时仅记录状态，满足条件后自动生效。
    /// </summary>
    protected void SetAnimationActive(bool active)
    {
        if (_wantsAnimation == active)
        {
            return;
        }

        _wantsAnimation = active;
        UpdateDriver();
    }

    /// <summary>
    /// 返回一个 0~1 的循环相位，每秒完成 <paramref name="cyclesPerSecond"/> 次循环。
    /// </summary>
    protected double AnimationPhase(double cyclesPerSecond)
    {
        if (!double.IsFinite(cyclesPerSecond) || cyclesPerSecond <= 0)
        {
            return 0;
        }

        double total = AnimationTime * cyclesPerSecond;
        return total - Math.Floor(total);
    }

    /// <summary>每帧回调，默认不做任何事；派生类可重写以更新额外状态。</summary>
    /// <param name="elapsed">距离上一帧的时间。</param>
    protected virtual void OnAnimationTick(TimeSpan elapsed)
    {
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        // IsEffectivelyVisible 不是 AvaloniaProperty；显式隐藏或挂载父级变化时主动校正一次，
        // 其余情况由 Arrange 和动画帧内的可见性检查兜底。
        if (ReferenceEquals(change.Property, IsVisibleProperty)
            || ReferenceEquals(change.Property, VisualParentProperty))
        {
            UpdateDriver();
        }
    }

    /// <inheritdoc />
    protected override Size ArrangeOverride(Size finalSize)
    {
        // 控件重新显示时通常伴随一次布局，在这里恢复动画
        UpdateDriver();
        return base.ArrangeOverride(finalSize);
    }

    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _isAttached = true;
        UpdateDriver();
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);
        _isAttached = false;
        UpdateDriver();
    }

    private void UpdateDriver()
    {
        bool shouldRun = _isAttached && IsEffectivelyVisible && _wantsAnimation;
        if (_driver.IsRunning == shouldRun)
        {
            return;
        }

        if (!shouldRun)
        {
            AnimationTime = 0;
        }

        _driver.SetActive(shouldRun);

        if (!shouldRun)
        {
            InvalidateVisual();
        }
    }

    private void OnFrame(TimeSpan elapsed)
    {
        // 父级被隐藏时不一定有属性通知，在帧内兜底停止；重新可见后由 Arrange 恢复
        if (!IsEffectivelyVisible)
        {
            _driver.SetActive(false);
            AnimationTime = 0;
            InvalidateVisual();
            return;
        }

        AnimationTime += elapsed.TotalSeconds;
        OnAnimationTick(elapsed);
    }
}
