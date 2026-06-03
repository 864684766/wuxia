using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Analysis;

/// <summary>
/// 按世界像素采样碰撞底图是否可走（可指定邻域膨胀）。
/// </summary>
public static class MapCollisionWorldWalkableChecker
{
  /// <summary>
  /// 世界点是否可走（使用 <see cref="MapCollisionMaskConfig.ObstacleInflatePixels"/>）。
  /// </summary>
  /// <param name="buffer">碰撞缓存。</param>
  /// <param name="worldX">世界 X。</param>
  /// <param name="worldY">世界 Y。</param>
  /// <returns>可走返回 true。</returns>
  public static bool IsWalkable(
    MapCollisionPixelBuffer buffer,
    float worldX,
    float worldY)
  {
    return IsWalkable(buffer, worldX, worldY, MapCollisionMaskConfig.ObstacleInflatePixels);
  }

  /// <summary>
  /// 世界点是否可走（指定膨胀半径）。
  /// </summary>
  /// <param name="buffer">碰撞缓存。</param>
  /// <param name="worldX">世界 X。</param>
  /// <param name="worldY">世界 Y。</param>
  /// <param name="inflatePixels">障碍膨胀半径。</param>
  /// <returns>可走返回 true。</returns>
  public static bool IsWalkable(
    MapCollisionPixelBuffer buffer,
    float worldX,
    float worldY,
    int inflatePixels)
  {
    if (inflatePixels <= 0)
    {
      return MapCollisionWorldPointWalkableChecker.IsWalkable(
        buffer, worldX, worldY);
    }
    return MapCollisionInflatedWalkableChecker.IsWalkable(
      buffer, worldX, worldY, inflatePixels);
  }
}
