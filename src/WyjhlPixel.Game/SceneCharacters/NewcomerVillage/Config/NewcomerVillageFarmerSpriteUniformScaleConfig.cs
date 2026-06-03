namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Config;

/// <summary>
/// 农夫三帧共用同一缩放（动作差异仅来自美术帧，代码不做额外呼吸缩放）。
/// </summary>
public static class NewcomerVillageFarmerSpriteUniformScaleConfig
{
  /// <summary>参考帧索引（用于确定共用 scale 源高度）。</summary>
  public const int ReferenceFrameIndex = 0;

  /// <summary>
  /// 缩放源高度（像素）：与整列高度一致，避免裁剪越界采到邻列。
  /// </summary>
  public const int ScaleSourceHeightPixels =
    NewcomerVillageFarmerSpriteConfig.ColumnHeightPixels;
}
