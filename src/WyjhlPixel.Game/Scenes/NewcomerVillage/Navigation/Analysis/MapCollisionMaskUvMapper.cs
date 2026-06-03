using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Analysis;

/// <summary>
/// 将底图世界像素映射到碰撞图纹理像素（等比缩放 + 垂直校准偏移）。
/// </summary>
public static class MapCollisionMaskUvMapper
{
  /// <summary>
  /// 世界像素映射到碰撞图采样坐标。
  /// </summary>
  /// <param name="worldPx">底图世界 X。</param>
  /// <param name="worldPy">底图世界 Y。</param>
  /// <param name="baseMapWidth">底图宽。</param>
  /// <param name="baseMapHeight">底图高。</param>
  /// <param name="collisionWidth">碰撞图宽。</param>
  /// <param name="collisionHeight">碰撞图高。</param>
  /// <returns>碰撞图 (px, py)。</returns>
  public static (int Px, int Py) Map(
    float worldPx,
    float worldPy,
    int baseMapWidth,
    int baseMapHeight,
    int collisionWidth,
    int collisionHeight)
  {
    float u = MapTextureU(worldPx, baseMapWidth, collisionWidth);
    float v = MapTextureV(worldPy, baseMapHeight, collisionHeight);
    return ((int)u, (int)v);
  }

  private static float MapTextureU(
    float worldPx,
    int baseMapWidth,
    int collisionWidth)
  {
    return worldPx / baseMapWidth * collisionWidth;
  }

  private static float MapTextureV(
    float worldPy,
    int baseMapHeight,
    int collisionHeight)
  {
    float samplingY = CollisionMaskOffsetYApplier.ToSamplingWorldY(worldPy);
    return samplingY / baseMapHeight * collisionHeight;
  }
}
