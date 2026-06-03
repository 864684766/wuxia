namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Analysis;

/// <summary>
/// 由阻挡掩码尺寸构建与掩码一致的行走分析网格。
/// </summary>
public static class MapWalkabilityGridFromMaskBuilder
{
  /// <summary>
  /// 使用掩码的列/行/格子边长创建网格（与 mask.Blocked 维度一致）。
  /// </summary>
  /// <param name="mask">阻挡掩码。</param>
  /// <returns>分析网格。</returns>
  public static MapWalkabilityGrid Build(MapAnalyzedBlockedMask mask)
  {
    return new MapWalkabilityGrid(
      mask.Columns,
      mask.Rows,
      mask.TileSize);
  }
}
