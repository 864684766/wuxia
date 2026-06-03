using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Analysis;

/// <summary>
/// 底图世界坐标映射到碰撞图纹理像素（含对齐偏移）。
/// </summary>
public static class MapCollisionWorldToTextureMapper
{
  /// <summary>
  /// 世界坐标映射为碰撞图 (px, py)。
  /// </summary>
  /// <param name="buffer">碰撞缓存。</param>
  /// <param name="worldX">世界 X。</param>
  /// <param name="worldY">世界 Y。</param>
  /// <returns>碰撞图纹理坐标。</returns>
  public static (int Px, int Py) Map(
    MapCollisionPixelBuffer buffer,
    float worldX,
    float worldY)
  {
    float sx = worldX - MapCollisionAlignConfig.WorldOffsetX;
    float sy = worldY - MapCollisionAlignConfig.WorldOffsetY;
    return MapCollisionMaskUvMapper.Map(
      sx, sy,
      buffer.BaseMapWidth, buffer.BaseMapHeight,
      buffer.CollisionWidth, buffer.CollisionHeight);
  }
}
