using WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Analysis;

/// <summary>
/// 为调试 overlay 构建地形分色网格。
/// </summary>
public static class MapAnalyzedDebugTerrainLabelBuilder
{
  /// <summary>
  /// 构建调试地形网格。
  /// </summary>
  /// <param name="grid">分析网格尺寸。</param>
  /// <param name="terrainBlocked">碰撞底图阻挡。</param>
  /// <param name="buildings">建筑阻挡。</param>
  /// <returns>地形网格。</returns>
  public static MapAnalyzedDebugTerrainGrid Build(
    MapWalkabilityGrid grid,
    bool[,] terrainBlocked,
    bool[,] buildings)
  {
    var kinds = new WalkabilityDebugTerrainKind[grid.Rows, grid.Columns];
    FillKinds(grid, kinds, terrainBlocked, buildings);
    return new MapAnalyzedDebugTerrainGrid(
      grid.Columns, grid.Rows, grid.TileSize, kinds);
  }

  private static void FillKinds(
    MapWalkabilityGrid grid,
    WalkabilityDebugTerrainKind[,] kinds,
    bool[,] terrainBlocked,
    bool[,] buildings)
  {
    for (int ty = 0; ty < grid.Rows; ty++)
    {
      for (int tx = 0; tx < grid.Columns; tx++)
      {
        kinds[ty, tx] = MapAnalyzedDebugTerrainKindResolver.Resolve(
          buildings, terrainBlocked,
          grid.Columns, grid.Rows, tx, ty);
      }
    }
  }
}
