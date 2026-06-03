namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

/// <summary>
/// 计算可完整容纳整张地图的缩放（contain，不裁切）。
/// </summary>
public static class CollisionMapAlignDebugContainZoomCalculator
{
  /// <summary>
  /// 取较小缩放比，使地图宽、高均落在视口内。
  /// </summary>
  /// <param name="viewportWidth">视口宽。</param>
  /// <param name="viewportHeight">视口高。</param>
  /// <param name="mapWidth">地图宽。</param>
  /// <param name="mapHeight">地图高。</param>
  /// <returns>缩放倍数。</returns>
  public static float Compute(
    int viewportWidth,
    int viewportHeight,
    int mapWidth,
    int mapHeight)
  {
    float zoomX = viewportWidth / (float)mapWidth;
    float zoomY = viewportHeight / (float)mapHeight;
    return System.MathF.Min(zoomX, zoomY);
  }
}
