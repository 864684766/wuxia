namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Analysis;

/// <summary>
/// 解析分析格在合并掩码中是否阻挡（与脚底像素规则一致，按格内全覆盖扫描）。
/// </summary>
public static class MapWalkabilityBlockedTileResolver
{
  /// <summary>
  /// 判定格子是否应阻挡。
  /// </summary>
  /// <param name="collision">碰撞缓存。</param>
  /// <param name="buildings">建筑阻挡。</param>
  /// <param name="columns">列数。</param>
  /// <param name="rows">行数。</param>
  /// <param name="tileX">列索引。</param>
  /// <param name="tileY">行索引。</param>
  /// <returns>是否阻挡。</returns>
  public static bool IsBlocked(
    MapCollisionPixelBuffer collision,
    bool[,] buildings,
    int columns,
    int rows,
    int tileX,
    int tileY)
  {
    if (MapBuildingEntranceCorridorOverrideChecker.IsForcedWalkable(tileX, tileY))
      return false;
    if (MapWalkabilityBuildingTileBlockedChecker.IsBlocked(
          buildings, columns, rows, tileX, tileY))
      return true;
    return MapCollisionTileRegionBlockedChecker.IsRegionBlocked(
      collision, tileX, tileY);
  }
}
