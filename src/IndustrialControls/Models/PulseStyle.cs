namespace IndustrialControls;

/// <summary>
/// 状态灯的呼吸/脉冲样式，在 <see cref="Controls.StatusLight.IsPulsing"/> 为 <c>true</c> 时生效。
/// </summary>
public enum PulseStyle
{
    /// <summary>光晕呼吸：灯珠常亮，光晕大小与浓度周期性变化。</summary>
    Halo,

    /// <summary>呼吸灯：灯珠亮度与光晕同步呼吸，暗态更暗、亮态更亮。</summary>
    Breath,

    /// <summary>涟漪：灯珠亮度基本稳定，光圈从灯珠向外扩散并淡出。</summary>
    Ripple,
}
