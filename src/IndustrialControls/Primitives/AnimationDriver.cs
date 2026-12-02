using System.Diagnostics;
using Avalonia.Controls;
using Avalonia.Threading;

namespace IndustrialControls.Primitives;

/// <summary>
/// 帧动画驱动器：在控件需要动画时以约 60 FPS 驱动回调并请求重绘。
/// </summary>
/// <remarks>
/// 每个控件持有自己的 <see cref="DispatcherTimer"/>，停止后不再占用 UI 线程；
/// 定时器只在控件位于可视树中且动画开关打开时运行。
/// </remarks>
internal sealed class AnimationDriver
{
    private const int FrameIntervalMilliseconds = 16;

    private readonly Control _owner;
    private readonly Action<TimeSpan> _onFrame;
    private DispatcherTimer? _timer;
    private long _lastTimestamp;
    private bool _active;

    public AnimationDriver(Control owner, Action<TimeSpan> onFrame)
    {
        _owner = owner ?? throw new ArgumentNullException(nameof(owner));
        _onFrame = onFrame ?? throw new ArgumentNullException(nameof(onFrame));
    }

    /// <summary>定时器当前是否在运行。</summary>
    public bool IsRunning => _timer is { IsEnabled: true };

    /// <summary>开启或停止动画帧。</summary>
    public void SetActive(bool active)
    {
        if (_active == active)
        {
            return;
        }

        _active = active;
        if (!active)
        {
            _timer?.Stop();
            return;
        }

        if (_timer is null)
        {
            _timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(FrameIntervalMilliseconds) };
            _timer.Tick += OnTick;
        }

        // 重新启动时重置基准时间，避免把停止期间的时间算进第一帧
        _lastTimestamp = Stopwatch.GetTimestamp();
        _timer.Start();
    }

    private void OnTick(object? sender, EventArgs e)
    {
        long now = Stopwatch.GetTimestamp();
        TimeSpan elapsed = Stopwatch.GetElapsedTime(_lastTimestamp, now);
        _lastTimestamp = now;

        _onFrame(elapsed);
        _owner.InvalidateVisual();
    }
}
