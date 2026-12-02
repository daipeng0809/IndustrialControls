namespace IndustrialControls.Demo.ViewModels;

/// <summary>动画样式选项：用于示例程序的样式下拉框。</summary>
/// <param name="Style">动画样式。</param>
/// <param name="Label">显示名称。</param>
public sealed record AnimationStyleOption(AnimationStyle Style, string Label);
