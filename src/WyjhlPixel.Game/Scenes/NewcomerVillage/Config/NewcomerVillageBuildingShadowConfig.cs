namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

/// <summary>
/// 建筑阴影开关与 layerDepth（阴影必须在建筑之下绘制）。
/// </summary>
public static class NewcomerVillageBuildingShadowConfig
{
  /// <summary>是否绘制建筑阴影贴图层。</summary>
  public const bool Enabled = true;

  /// <summary>阴影 layerDepth 相对建筑的后置偏移（更小=先画）。</summary>
  public const float LayerDepthBehindBias = 0.004f;
}
