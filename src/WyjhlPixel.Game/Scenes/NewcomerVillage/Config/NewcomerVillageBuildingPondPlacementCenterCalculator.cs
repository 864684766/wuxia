using Microsoft.Xna.Framework;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Debug;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

/// <summary>
/// 根据 S029/S030/S041/S042 四块并集计算水池底部中心世界坐标。
/// </summary>
public static class NewcomerVillageBuildingPondPlacementCenterCalculator
{
  /// <summary>
  /// 计算水池底部中心（四块交界略偏南，落在 S041/S042 草地）。
  /// </summary>
  /// <returns>世界坐标底部中心。</returns>
  public static Vector2 Compute()
  {
    float centerX = ComputeCenterX();
    float centerY = ComputeCenterY();
    return new Vector2(centerX, centerY);
  }

  private static float ComputeCenterX()
  {
    int minSx = ResolveSectorX(NewcomerVillageBuildingPondQuadSectorConfig.SectorIdNorthWest);
    int maxSx = ResolveSectorX(NewcomerVillageBuildingPondQuadSectorConfig.SectorIdNorthEast);
    return ComputeAxisCenter(minSx, maxSx + 1);
  }

  private static float ComputeCenterY()
  {
    int minSy = ResolveSectorY(NewcomerVillageBuildingPondQuadSectorConfig.SectorIdNorthWest);
    int maxSy = ResolveSectorY(NewcomerVillageBuildingPondQuadSectorConfig.SectorIdSouthWest);
    float center = ComputeRowCenter(minSy, maxSy + 1);
    return center + NewcomerVillageBuildingPondQuadSectorConfig.BottomCenterSouthBiasPixels;
  }

  private static int ResolveSectorX(int sectorId)
  {
    int index = sectorId - 1;
    return index % MapDebugGridConfig.SectorCountX;
  }

  private static int ResolveSectorY(int sectorId)
  {
    int index = sectorId - 1;
    return index / MapDebugGridConfig.SectorCountX;
  }

  private static float ComputeAxisCenter(int minIndex, int maxIndexExclusive)
  {
    float size = MapDebugSectorWorldSizeCalculator.GetSectorWidth();
    return ComputeSpanCenter(minIndex, maxIndexExclusive, size);
  }

  private static float ComputeRowCenter(int minIndex, int maxIndexExclusive)
  {
    float size = MapDebugSectorWorldSizeCalculator.GetSectorHeight();
    return ComputeSpanCenter(minIndex, maxIndexExclusive, size);
  }

  private static float ComputeSpanCenter(
    int minIndex,
    int maxIndexExclusive,
    float sectorSize)
  {
    float min = minIndex * sectorSize;
    float max = maxIndexExclusive * sectorSize;
    return (min + max) * 0.5f;
  }
}
