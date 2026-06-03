namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Analysis;

/// <summary>
/// 合并碰撞底图与建筑为统一格子阻挡掩码。
/// </summary>
public static class MapBlockedMaskBuilder
{
  /// <summary>
  /// 构建最终阻挡掩码。
  /// </summary>
  /// <param name="collision">碰撞缓存。</param>
  /// <param name="buildings">建筑阻挡。</param>
  /// <param name="rows">行数。</param>
  /// <param name="cols">列数。</param>
  /// <returns>阻挡掩码。</returns>
  public static bool[,] Build(
    MapCollisionPixelBuffer collision,
    bool[,] buildings,
    int rows,
    int cols)
  {
    var blocked = new bool[rows, cols];
    for (int ty = 0; ty < rows; ty++)
    {
      for (int tx = 0; tx < cols; tx++)
      {
        blocked[ty, tx] = MapWalkabilityBlockedTileResolver.IsBlocked(
          collision, buildings, cols, rows, tx, ty);
      }
    }
    return blocked;
  }
}
