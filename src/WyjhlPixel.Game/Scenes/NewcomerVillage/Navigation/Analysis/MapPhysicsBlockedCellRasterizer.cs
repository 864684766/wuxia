using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Analysis;

/// <summary>
/// 4px 格内逐世界像素采样碰撞底图，格内任一点黑则阻挡。
/// </summary>
public static class MapPhysicsBlockedCellRasterizer
{
  /// <summary>
  /// 格内是否存在碰撞图阻挡像素。
  /// </summary>
  /// <param name="buffer">碰撞缓存。</param>
  /// <param name="tileX">列索引。</param>
  /// <param name="tileY">行索引。</param>
  /// <param name="cellSize">格子边长。</param>
  /// <returns>是否阻挡。</returns>
  public static bool IsCellBlocked(
    MapCollisionPixelBuffer buffer,
    int tileX,
    int tileY,
    int cellSize)
  {
    int x0 = tileX * cellSize;
    int y0 = tileY * cellSize;
    return ScanCell(buffer, x0, y0, cellSize);
  }

  private static bool ScanCell(
    MapCollisionPixelBuffer buffer,
    int x0,
    int y0,
    int cellSize)
  {
    for (int dy = 0; dy < cellSize; dy++)
    {
      for (int dx = 0; dx < cellSize; dx++)
      {
        if (IsWorldPixelBlocked(buffer, x0 + dx, y0 + dy))
          return true;
      }
    }
    return false;
  }

  private static bool IsWorldPixelBlocked(
    MapCollisionPixelBuffer buffer,
    int worldX,
    int worldY)
  {
    if (MapForcedWalkablePatchChecker.IsForcedWalkable(worldX, worldY))
      return false;
    var (px, py) = MapCollisionWorldToTextureMapper.Map(
      buffer, worldX + 0.5f, worldY + 0.5f);
    return !MapCollisionBitmapPixelWalkableChecker.IsWalkable(buffer, px, py);
  }
}
