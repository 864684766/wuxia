namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

/// <summary>
/// 建筑精灵表抠图与描边清除参数。
/// </summary>
public static class NewcomerVillageBuildingSpriteAlphaKeyConfig
{
  /// <summary>视为背景的最小 R/G/B 分量。</summary>
  public const byte BackgroundMinChannel = 228;

  /// <summary>边缘柔化宽度（收窄以减少灰边）。</summary>
  public const int EdgeFadeRange = 6;

  /// <summary>低饱和度上限（灰白底判定）。</summary>
  public const int MaxGraySaturation = 32;

  /// <summary>描边清除：近白/浅灰像素亮度下限。</summary>
  public const byte HaloStripMinChannel = 142;

  /// <summary>描边清除：低饱和度上限。</summary>
  public const int HaloMaxSaturation = 64;

  /// <summary>半透明边缘清除：Alpha 低于此值且靠边则剔除。</summary>
  public const byte FringeMaxAlpha = 232;

  /// <summary>色度边缘清除：浅色饱和度上限。</summary>
  public const int ChromaEdgeMaxSaturation = 72;

  /// <summary>色度边缘清除：最小亮度。</summary>
  public const byte ChromaEdgeMinChannel = 108;

  /// <summary>保留为不透明主体的最低 Alpha。</summary>
  public const byte OpaqueBodyMinAlpha = 200;

  /// <summary>描边清除重复遍数。</summary>
  public const int HaloStripPassCount = 3;

  /// <summary>浅灰色度边缘清除重复遍数。</summary>
  public const int ChromaStripPassCount = 2;
}
