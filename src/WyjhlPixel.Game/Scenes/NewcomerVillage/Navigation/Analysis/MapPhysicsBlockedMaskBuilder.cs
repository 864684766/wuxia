using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Analysis;

/// <summary>
/// 物理阻挡掩码：碰撞 PNG 栅格化 + 建筑 + 入口走廊。
/// </summary>
public static class MapPhysicsBlockedMaskBuilder
{
  /// <summary>
  /// 构建阻挡掩码。
  /// </summary>
  /// <param name="collision">碰撞 PNG 缓存。</param>
  /// <param name="buildings">8px 建筑格。</param>
  /// <param name="grid">物理网格。</param>
  /// <returns>阻挡掩码。</returns>
  public static bool[,] Build(
    MapCollisionPixelBuffer collision,
    bool[,] buildings,
    MapWalkabilityGrid grid)
  {
    var blocked = new bool[grid.Rows, grid.Columns];
    FillCells(blocked, collision, buildings, grid);
    return blocked;
  }

  private static void FillCells(
    bool[,] blocked,
    MapCollisionPixelBuffer collision,
    bool[,] buildings,
    MapWalkabilityGrid grid)
  {
    int tile8 = MapAnalysisConfig.TileSize;
    int cell = grid.TileSize;
    for (int ty = 0; ty < grid.Rows; ty++)
    {
      for (int tx = 0; tx < grid.Columns; tx++)
      {
        blocked[ty, tx] = IsCellBlocked(
          collision, buildings, grid, tx, ty, tile8, cell);
      }
    }
  }

  private static bool IsCellBlocked(
    MapCollisionPixelBuffer collision,
    bool[,] buildings,
    MapWalkabilityGrid grid,
    int tx,
    int ty,
    int tile8,
    int cellSize)
  {
    if (IsBuildingOrEntranceBlocked(buildings, grid, tx, ty, tile8, cellSize))
      return true;
    return MapPhysicsBlockedCellRasterizer.IsCellBlocked(
      collision, tx, ty, cellSize);
  }

  private static bool IsBuildingOrEntranceBlocked(
    bool[,] buildings,
    MapWalkabilityGrid grid,
    int tx,
    int ty,
    int tile8,
    int cellSize)
  {
    float cx = tx * cellSize + cellSize * 0.5f;
    float cy = ty * cellSize + cellSize * 0.5f;
    int t8x = (int)(cx / tile8);
    int t8y = (int)(cy / tile8);
    if (MapBuildingEntranceCorridorOverrideChecker.IsForcedWalkable(t8x, t8y))
      return false;
    return MapWalkabilityBuildingTileBlockedChecker.IsBlocked(
      buildings, buildings.GetLength(1), buildings.GetLength(0), t8x, t8y);
  }
}
