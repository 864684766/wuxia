using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Analysis;

/// <summary>
/// 碰撞底图像素坐标与世界坐标互映（含垂直校准偏移）。
/// </summary>
public static class MapCollisionBitmapToWorldCoordMapper
{
  /// <summary>
  /// 纹理列左缘对应的世界 X。
  /// </summary>
  /// <param name="buffer">碰撞缓存。</param>
  /// <param name="px">纹理列。</param>
  /// <returns>世界 X。</returns>
  public static float MapPixelLeftX(MapCollisionPixelBuffer buffer, int px)
  {
    return px / (float)buffer.CollisionWidth * buffer.BaseMapWidth;
  }

  /// <summary>
  /// 纹理列右缘对应的世界 X。
  /// </summary>
  /// <param name="buffer">碰撞缓存。</param>
  /// <param name="px">纹理列。</param>
  /// <returns>世界 X。</returns>
  public static float MapPixelRightX(MapCollisionPixelBuffer buffer, int px)
  {
    return (px + 1) / (float)buffer.CollisionWidth * buffer.BaseMapWidth;
  }

  /// <summary>
  /// 纹理行上缘对应的世界 Y。
  /// </summary>
  /// <param name="buffer">碰撞缓存。</param>
  /// <param name="py">纹理行。</param>
  /// <returns>世界 Y。</returns>
  public static float MapPixelTopY(MapCollisionPixelBuffer buffer, int py)
  {
    float mapped = py / (float)buffer.CollisionHeight * buffer.BaseMapHeight;
    return CollisionMaskOffsetYApplier.ToMappedWorldY(mapped);
  }

  /// <summary>
  /// 纹理行下缘对应的世界 Y。
  /// </summary>
  /// <param name="buffer">碰撞缓存。</param>
  /// <param name="py">纹理行。</param>
  /// <returns>世界 Y。</returns>
  public static float MapPixelBottomY(MapCollisionPixelBuffer buffer, int py)
  {
    float mapped = (py + 1) / (float)buffer.CollisionHeight * buffer.BaseMapHeight;
    return CollisionMaskOffsetYApplier.ToMappedWorldY(mapped);
  }
}
