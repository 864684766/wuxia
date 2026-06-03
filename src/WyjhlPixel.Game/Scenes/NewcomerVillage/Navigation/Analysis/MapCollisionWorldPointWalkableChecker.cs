using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Analysis;

/// <summary>
/// 单世界点采样碰撞图单像素是否可走（无邻域膨胀）。
/// </summary>
public static class MapCollisionWorldPointWalkableChecker
{
  /// <summary>
  /// 世界点对应碰撞像素是否可走。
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
    if (MapForcedWalkablePatchChecker.IsForcedWalkable(worldX, worldY))
      return true;
    if (MapCollisionWorldBoundsChecker.IsOutsideBaseMap(buffer, worldX, worldY))
      return false;
    return IsCollisionPixelWalkable(buffer, worldX, worldY);
  }

  private static bool IsCollisionPixelWalkable(
    MapCollisionPixelBuffer buffer,
    float worldX,
    float worldY)
  {
    var (px, py) = MapCollisionWorldToTextureMapper.Map(buffer, worldX, worldY);
    if (MapCollisionMaskOutOfBoundsChecker.IsOutOfBounds(
          px, py, buffer.CollisionWidth, buffer.CollisionHeight))
      return false;
    var pixel = buffer.GetCollisionPixel(px, py);
    return MapCollisionPixelWalkableChecker.IsWalkable(pixel);
  }
}
