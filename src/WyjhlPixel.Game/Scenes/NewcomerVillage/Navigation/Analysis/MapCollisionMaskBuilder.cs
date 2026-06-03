namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Analysis;

/// <summary>
/// 由碰撞像素缓存构建格子级地形阻挡（格内任一点不可走则该格阻挡）。
/// </summary>
public static class MapCollisionMaskBuilder
{
  /// <summary>
  /// 构建地形阻挡掩码（与脚底像素规则一致，供调试 overlay）。
  /// </summary>
  /// <param name="buffer">碰撞缓存。</param>
  /// <param name="grid">分析网格。</param>
  /// <returns>地形阻挡掩码。</returns>
  public static bool[,] BuildTerrainFlags(
    MapCollisionPixelBuffer buffer,
    MapWalkabilityGrid grid)
  {
    var blocked = new bool[grid.Rows, grid.Columns];
    FillFlags(buffer, grid, blocked);
    return blocked;
  }

  private static void FillFlags(
    MapCollisionPixelBuffer buffer,
    MapWalkabilityGrid grid,
    bool[,] blocked)
  {
    for (int ty = 0; ty < grid.Rows; ty++)
    {
      for (int tx = 0; tx < grid.Columns; tx++)
      {
        blocked[ty, tx] = MapCollisionTileRegionBlockedChecker.IsRegionBlocked(
          buffer, tx, ty);
      }
    }
  }
}
