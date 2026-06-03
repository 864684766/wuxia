namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Analysis;

/// <summary>
/// 安全查询建筑阻挡格（越界视为阻挡）。
/// </summary>
public static class MapWalkabilityBuildingTileBlockedChecker
{
  /// <summary>
  /// 建筑格是否阻挡。
  /// </summary>
  /// <param name="buildings">建筑掩码。</param>
  /// <param name="columns">列数。</param>
  /// <param name="rows">行数。</param>
  /// <param name="tileX">列索引。</param>
  /// <param name="tileY">行索引。</param>
  /// <returns>是否阻挡。</returns>
  public static bool IsBlocked(
    bool[,] buildings,
    int columns,
    int rows,
    int tileX,
    int tileY)
  {
    if (!MapWalkabilityTileBoundsChecker.IsWithinGrid(columns, rows, tileX, tileY))
      return true;
    return buildings[tileY, tileX];
  }
}
