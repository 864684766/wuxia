namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Analysis;

/// <summary>
/// 判断 8×8 格内是否存在碰撞图阻挡像素（用于调试 overlay 格子）。
/// </summary>
public static class MapCollisionTileRegionBlockedChecker
{
  /// <summary>
  /// 格内任一点在碰撞图上不可走则视为阻挡。
  /// </summary>
  /// <param name="buffer">碰撞缓存。</param>
  /// <param name="tileX">列索引。</param>
  /// <param name="tileY">行索引。</param>
  /// <returns>是否阻挡。</returns>
  public static bool IsRegionBlocked(
    MapCollisionPixelBuffer buffer,
    int tileX,
    int tileY)
  {
    int size = buffer.TileSize;
    int x0 = tileX * size;
    int y0 = tileY * size;
    return ScanRegion(buffer, x0, y0, size);
  }

  private static bool ScanRegion(
    MapCollisionPixelBuffer buffer,
    int x0,
    int y0,
    int size)
  {
    for (int dy = 0; dy < size; dy++)
    {
      for (int dx = 0; dx < size; dx++)
      {
        if (!MapCollisionWorldWalkableChecker.IsWalkable(
              buffer, x0 + dx, y0 + dy))
          return true;
      }
    }
    return false;
  }
}
