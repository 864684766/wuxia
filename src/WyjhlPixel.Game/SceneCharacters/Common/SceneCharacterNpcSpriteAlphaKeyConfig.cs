namespace WyjhlPixel.Game.SceneCharacters.Common;

/// <summary>
/// 场景 NPC 精灵抠图与描边清除参数（比主角略激进，专清 PS 导出灰白抗锯齿边）。
/// </summary>
public static class SceneCharacterNpcSpriteAlphaKeyConfig
{
  /// <summary>近白/浅灰光晕清除：最小 R/G/B 分量（主角 210）。</summary>
  public const byte HaloStripMinChannel = 200;

  /// <summary>光晕清除：低饱和度上限。</summary>
  public const int HaloMaxSaturation = 35;

  /// <summary>光晕清除重复遍数（多层 254 描边需多遍剥离）。</summary>
  public const int HaloStripPassCount = 4;

  /// <summary>浅灰度边缘清除：最小亮度。</summary>
  public const byte ChromaEdgeMinChannel = 180;

  /// <summary>浅灰度边缘清除：饱和度上限。</summary>
  public const int ChromaEdgeMaxSaturation = 40;

  /// <summary>浅灰度边缘清除重复遍数。</summary>
  public const int ChromaStripPassCount = 2;

  /// <summary>深灰中性边缘清除：最小亮度（仅极低饱和）。</summary>
  public const byte NeutralGrayEdgeMinChannel = 168;

  /// <summary>深灰中性边缘清除：饱和度上限。</summary>
  public const int NeutralGrayEdgeMaxSaturation = 22;

  /// <summary>深灰中性边缘清除重复遍数。</summary>
  public const int NeutralGrayStripPassCount = 1;
}
