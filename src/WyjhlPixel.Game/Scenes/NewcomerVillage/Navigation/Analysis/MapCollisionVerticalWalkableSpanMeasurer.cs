using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Analysis;

/// <summary>
/// 测量某一世界 X 上连续可走区域的纵向跨度（无膨胀，用于窄道判定）。
/// </summary>
public static class MapCollisionVerticalWalkableSpanMeasurer
{
  /// <summary>
  /// 以 centerY 为中心向上、下扫描可走跨度。
  /// </summary>
  /// <param name="buffer">碰撞缓存。</param>
  /// <param name="worldX">世界 X。</param>
  /// <param name="centerY">扫描中心 Y。</param>
  /// <returns>可走高度（世界像素）。</returns>
  public static float Measure(
    MapCollisionPixelBuffer buffer,
    float worldX,
    float centerY)
  {
    int max = MapCollisionMaskConfig.NarrowCorridorScanMaxPixels;
    float top = ScanFromCenter(buffer, worldX, centerY, -1, max);
    float bottom = ScanFromCenter(buffer, worldX, centerY, 1, max);
    return bottom - top;
  }

  private static float ScanFromCenter(
    MapCollisionPixelBuffer buffer,
    float worldX,
    float centerY,
    int stepSign,
    int maxPixels)
  {
    float edge = centerY;
    for (int i = 0; i <= maxPixels; i++)
    {
      float y = centerY + stepSign * i;
      if (!MapCollisionWorldPointWalkableChecker.IsWalkable(buffer, worldX, y))
        break;
      edge = y;
    }
    return edge;
  }
}
