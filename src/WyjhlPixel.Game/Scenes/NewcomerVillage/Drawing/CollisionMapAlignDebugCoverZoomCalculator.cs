namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

/// <summary>
/// 计算铺满视口的缩放（cover，可裁切边缘，无黑边）。
/// </summary>
public static class CollisionMapAlignDebugCoverZoomCalculator
{
  /// <summary>
  /// 取较大缩放比，使地图覆盖整个视口。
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
    return System.MathF.Max(zoomX, zoomY);
  }
}
