namespace IndustrialControls;

/// <summary>
/// <see cref="Controls.LoadingRing"/> 的旋转样式。
/// </summary>
public enum SpinStyle
{
    /// <summary>弧形拖尾：一段约 280° 的圆弧，尾部透明度渐隐。</summary>
    Arc,

    /// <summary>彗星：短拖尾 + 高亮头部，速度感更强。</summary>
    Comet,

    /// <summary>虚线：均匀分布的点划沿圆周旋转，适合“等待/轮询”语义。</summary>
    Dashes,
}
