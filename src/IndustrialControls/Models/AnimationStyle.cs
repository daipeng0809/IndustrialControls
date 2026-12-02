namespace IndustrialControls;

/// <summary>
/// 进度条/环形控件的动画样式。所有样式均为本库原创的通用几何效果，不依赖任何第三方素材。
/// </summary>
public enum AnimationStyle
{
    /// <summary>不显示动画（与 <c>IsAnimated = false</c> 等效）。</summary>
    None,

    /// <summary>
    /// 流动斜纹：45° 斜向条纹沿填充方向循环移动，类似工业现场的“理发店条纹”进度指示。
    /// </summary>
    Stripes,

    /// <summary>
    /// 高光扫掠：一条柔和的亮带周期性扫过填充区域，适合强调“正在处理”。
    /// </summary>
    Shimmer,

    /// <summary>
    /// 呼吸：填充亮度与柔光周期性明暗变化，安静、低干扰。
    /// </summary>
    Pulse,

    /// <summary>
    /// 流光：带拖尾的亮光头沿填充方向循环移动，动感最强，适合重点指标。
    /// </summary>
    Comet,
}
