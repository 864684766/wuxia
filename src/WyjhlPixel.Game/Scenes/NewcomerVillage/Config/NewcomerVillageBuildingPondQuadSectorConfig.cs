namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

/// <summary>
/// 石砌水池目标所在的四块调试区块编号（S029–S030 与 S041–S042）。
/// </summary>
public static class NewcomerVillageBuildingPondQuadSectorConfig
{
  /// <summary>左上区块编号。</summary>
  public const int SectorIdNorthWest = 29;

  /// <summary>右上区块编号。</summary>
  public const int SectorIdNorthEast = 30;

  /// <summary>左下区块编号。</summary>
  public const int SectorIdSouthWest = 41;

  /// <summary>右下区块编号。</summary>
  public const int SectorIdSouthEast = 42;

  /// <summary>底部锚点相对四块几何中心的南向微调（世界像素）。</summary>
  public const float BottomCenterSouthBiasPixels = 18f;
}
