using Microsoft.Xna.Framework;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Debug;

/// <summary>
/// 由世界坐标计算区块编号。
/// </summary>
public static class MapDebugSectorIdCalculator
{
  /// <summary>
  /// 计算世界点所在区块。
  /// </summary>
  /// <param name="world">世界坐标。</param>
  /// <returns>区块指标。</returns>
  public static MapDebugSectorMetrics FromWorld(Vector2 world)
  {
    return FromWorld(world.X, world.Y);
  }

  /// <summary>
  /// 计算世界点所在区块。
  /// </summary>
  /// <param name="worldX">世界 X。</param>
  /// <param name="worldY">世界 Y。</param>
  /// <returns>区块指标。</returns>
  public static MapDebugSectorMetrics FromWorld(float worldX, float worldY)
  {
    int sx = ComputeIndex(worldX, MapDebugSectorWorldSizeCalculator.GetSectorWidth(), MapDebugGridConfig.SectorCountX);
    int sy = ComputeIndex(worldY, MapDebugSectorWorldSizeCalculator.GetSectorHeight(), MapDebugGridConfig.SectorCountY);
    int id = sy * MapDebugGridConfig.SectorCountX + sx + 1;
    return new MapDebugSectorMetrics(sx, sy, id);
  }

  private static int ComputeIndex(float coord, float sectorSize, int maxCount)
  {
    int index = (int)(coord / sectorSize);
    if (index < 0)
      return 0;
    if (index >= maxCount)
      return maxCount - 1;
    return index;
  }
}
