using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

/// <summary>
/// 对照模式缩放：cover 铺满无黑边，contain 整图可见。
/// </summary>
public static class CollisionMapAlignDebugZoomResolver
{
  /// <summary>
  /// 解析当前应对照模式使用的缩放。
  /// </summary>
  /// <param name="viewportWidth">视口宽。</param>
  /// <param name="viewportHeight">视口高。</param>
  /// <param name="mapWidth">地图宽。</param>
  /// <param name="mapHeight">地图高。</param>
  /// <returns>缩放倍数。</returns>
  public static float Resolve(
    int viewportWidth,
    int viewportHeight,
    int mapWidth,
    int mapHeight)
  {
    if (NewcomerVillageCollisionAlignDebugConfig.UseCoverZoom)
    {
      return CollisionMapAlignDebugCoverZoomCalculator.Compute(
        viewportWidth, viewportHeight, mapWidth, mapHeight);
    }
    return CollisionMapAlignDebugContainZoomCalculator.Compute(
      viewportWidth, viewportHeight, mapWidth, mapHeight);
  }
}
