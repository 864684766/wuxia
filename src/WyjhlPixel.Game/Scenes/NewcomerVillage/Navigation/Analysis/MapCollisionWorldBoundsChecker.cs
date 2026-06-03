namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Analysis;

/// <summary>
/// 判断世界坐标是否在底图范围内。
/// </summary>
public static class MapCollisionWorldBoundsChecker
{
  /// <summary>
  /// 是否落在底图外（底图外视为不可走）。
  /// </summary>
  /// <param name="buffer">碰撞缓存。</param>
  /// <param name="worldX">世界 X。</param>
  /// <param name="worldY">世界 Y。</param>
  /// <returns>是否越界。</returns>
  public static bool IsOutsideBaseMap(
    MapCollisionPixelBuffer buffer,
    float worldX,
    float worldY)
  {
    return worldX < 0f || worldY < 0f
      || worldX >= buffer.BaseMapWidth
      || worldY >= buffer.BaseMapHeight;
  }
}
