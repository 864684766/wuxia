namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Analysis;

/// <summary>
/// 直接读取碰撞底图纹理像素是否可走（与 PNG 黑白一致）。
/// </summary>
public static class MapCollisionBitmapPixelWalkableChecker
{
  /// <summary>
  /// 碰撞图像素是否可走。
  /// </summary>
  /// <param name="buffer">碰撞缓存。</param>
  /// <param name="px">纹理 X。</param>
  /// <param name="py">纹理 Y。</param>
  /// <returns>可走返回 true；越界视为阻挡。</returns>
  public static bool IsWalkable(
    MapCollisionPixelBuffer buffer,
    int px,
    int py)
  {
    if (MapCollisionMaskOutOfBoundsChecker.IsOutOfBounds(
          px, py, buffer.CollisionWidth, buffer.CollisionHeight))
      return false;
    var pixel = buffer.GetCollisionPixel(px, py);
    return MapCollisionPixelWalkableChecker.IsWalkable(pixel);
  }
}
