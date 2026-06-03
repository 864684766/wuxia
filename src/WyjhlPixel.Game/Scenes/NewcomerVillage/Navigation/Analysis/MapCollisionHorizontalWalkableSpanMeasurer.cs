using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Analysis;

/// <summary>
/// 测量某一世界 Y 上连续可走区域的横向跨度（无膨胀，用于窄道判定）。
/// </summary>
public static class MapCollisionHorizontalWalkableSpanMeasurer
{
  /// <summary>
  /// 以 centerX 为中心向左、右扫描可走跨度。
  /// </summary>
  /// <param name="buffer">碰撞缓存。</param>
  /// <param name="worldY">世界 Y。</param>
  /// <param name="centerX">扫描中心 X。</param>
  /// <returns>可走宽度（世界像素）。</returns>
  public static float Measure(
    MapCollisionPixelBuffer buffer,
    float worldY,
    float centerX)
  {
    int max = MapCollisionMaskConfig.NarrowCorridorScanMaxPixels;
    float left = ScanFromCenter(buffer, worldY, centerX, -1, max);
    float right = ScanFromCenter(buffer, worldY, centerX, 1, max);
    return right - left;
  }

  private static float ScanFromCenter(
    MapCollisionPixelBuffer buffer,
    float worldY,
    float centerX,
    int stepSign,
    int maxPixels)
  {
    float edge = centerX;
    for (int i = 0; i <= maxPixels; i++)
    {
      float x = centerX + stepSign * i;
      if (!MapCollisionWorldPointWalkableChecker.IsWalkable(buffer, x, worldY))
        break;
      edge = x;
    }
    return edge;
  }
}
