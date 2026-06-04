namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

/// <summary>
/// 新手村水面流动动画参数。
/// </summary>
public static class NewcomerVillageWaterFlowConfig
{
  /// <summary>动画帧数（由 generate_water_flow_frames.py 生成）。</summary>
  public const int FrameCount = 8;

  /// <summary>完整循环时长（秒）。</summary>
  public const float CycleSeconds = 1.1f;

  /// <summary>高亮层绘制强度（加法混合）。</summary>
  public const float HighlightDrawStrength = 0.72f;
}
