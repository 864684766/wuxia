namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

/// <summary>
/// 建筑精灵表抠图参数（灰白底转透明）。
/// </summary>
public static class NewcomerVillageSpriteConfig
{
  /// <summary>视为背景的最小 R/G/B 分量（仅低饱和灰白像素）。</summary>
  public const byte BackgroundMinChannel = 230;

  /// <summary>边缘柔化区间宽度（收窄以减少半透明描边）。</summary>
  public const int EdgeFadeRange = 22;

  /// <summary>低饱和度上限：判定灰白抗锯齿边。</summary>
  public const int MaxGraySaturation = 30;
}
