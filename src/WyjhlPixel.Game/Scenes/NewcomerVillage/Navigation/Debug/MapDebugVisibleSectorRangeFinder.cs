using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Debug;

/// <summary>
/// 根据相机视口计算可见区块范围。
/// </summary>
public static class MapDebugVisibleSectorRangeFinder
{
  /// <summary>
  /// 查找可见区块索引范围（含 1 格边距）。
  /// </summary>
  /// <param name="worldMinX">可见世界左。</param>
  /// <param name="worldMaxX">可见世界右。</param>
  /// <param name="worldMinY">可见世界上。</param>
  /// <param name="worldMaxY">可见世界下。</param>
  /// <returns>区块范围。</returns>
  public static MapDebugVisibleSectorRange Find(
    float worldMinX,
    float worldMaxX,
    float worldMinY,
    float worldMaxY)
  {
    float sectorW = MapDebugSectorWorldSizeCalculator.GetSectorWidth();
    float sectorH = MapDebugSectorWorldSizeCalculator.GetSectorHeight();
    int minX = ClampIndex((int)(worldMinX / sectorW) - 1, MapDebugGridConfig.SectorCountX);
    int maxX = ClampIndex((int)(worldMaxX / sectorW) + 1, MapDebugGridConfig.SectorCountX);
    int minY = ClampIndex((int)(worldMinY / sectorH) - 1, MapDebugGridConfig.SectorCountY);
    int maxY = ClampIndex((int)(worldMaxY / sectorH) + 1, MapDebugGridConfig.SectorCountY);
    return new MapDebugVisibleSectorRange(minX, maxX, minY, maxY);
  }

  private static int ClampIndex(int value, int maxExclusive)
  {
    if (value < 0)
      return 0;
    if (value >= maxExclusive)
      return maxExclusive - 1;
    return value;
  }
}
