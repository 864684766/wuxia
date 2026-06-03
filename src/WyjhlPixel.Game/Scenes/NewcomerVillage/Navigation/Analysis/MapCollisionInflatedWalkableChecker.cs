namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Analysis;

/// <summary>
/// 碰撞图纹理邻域内均为可走才视为可走（障碍外扩，减轻贴崖）。
/// </summary>
public static class MapCollisionInflatedWalkableChecker
{
  /// <summary>
  /// 世界点及碰撞图邻域均可走才返回 true。
  /// </summary>
  /// <param name="buffer">碰撞缓存。</param>
  /// <param name="worldX">世界 X。</param>
  /// <param name="worldY">世界 Y。</param>
  /// <param name="inflatePixels">膨胀半径（碰撞图像素）。</param>
  /// <returns>是否可走。</returns>
  public static bool IsWalkable(
    MapCollisionPixelBuffer buffer,
    float worldX,
    float worldY,
    int inflatePixels)
  {
    if (!MapCollisionWorldPointWalkableChecker.IsWalkable(
          buffer, worldX, worldY))
      return false;
    var (cx, cy) = MapCollisionWorldToTextureMapper.Map(buffer, worldX, worldY);
    return IsNeighborhoodWalkable(buffer, cx, cy, inflatePixels);
  }

  private static bool IsNeighborhoodWalkable(
    MapCollisionPixelBuffer buffer,
    int centerPx,
    int centerPy,
    int radius)
  {
    for (int dy = -radius; dy <= radius; dy++)
    {
      for (int dx = -radius; dx <= radius; dx++)
      {
        if (!IsOffsetPixelWalkable(buffer, centerPx, centerPy, dx, dy))
          return false;
      }
    }
    return true;
  }

  private static bool IsOffsetPixelWalkable(
    MapCollisionPixelBuffer buffer,
    int centerPx,
    int centerPy,
    int dx,
    int dy)
  {
    int px = centerPx + dx;
    int py = centerPy + dy;
    if (MapCollisionMaskOutOfBoundsChecker.IsOutOfBounds(
          px, py, buffer.CollisionWidth, buffer.CollisionHeight))
      return false;
    var pixel = buffer.GetCollisionPixel(px, py);
    return MapCollisionPixelWalkableChecker.IsWalkable(pixel);
  }
}
