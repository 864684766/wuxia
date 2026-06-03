using WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Analysis;

/// <summary>
/// 为调试 overlay 解析单格地形类别。
/// </summary>
public static class MapAnalyzedDebugTerrainKindResolver
{
  /// <summary>
  /// 解析格子调试地形（建筑优先于底图阻挡）。
  /// </summary>
  /// <param name="buildings">建筑阻挡掩码。</param>
  /// <param name="terrainBlocked">碰撞底图阻挡。</param>
  /// <param name="columns">列数。</param>
  /// <param name="rows">行数。</param>
  /// <param name="tileX">列索引。</param>
  /// <param name="tileY">行索引。</param>
  /// <returns>地形类别。</returns>
  public static WalkabilityDebugTerrainKind Resolve(
    bool[,] buildings,
    bool[,] terrainBlocked,
    int columns,
    int rows,
    int tileX,
    int tileY)
  {
    if (!MapWalkabilityTileBoundsChecker.IsWithinGrid(columns, rows, tileX, tileY))
      return WalkabilityDebugTerrainKind.TerrainBlocked;
    if (buildings[tileY, tileX])
      return WalkabilityDebugTerrainKind.Building;
    if (terrainBlocked[tileY, tileX])
      return WalkabilityDebugTerrainKind.TerrainBlocked;
    return WalkabilityDebugTerrainKind.None;
  }
}
